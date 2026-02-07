#!/usr/bin/env node

/**
 * Car2DB API CLI Search Tool
 * 
 * Interactive command-line interface for searching and exploring vehicle data.
 * 
 * Usage:
 *   node cli-search.js "BMW X5"
 *   # or run without arguments for interactive mode
 *   node cli-search.js
 * 
 * Environment variables:
 *   CAR2DB_API_KEY - Your Car2DB API key (required)
 *   CAR2DB_REFERER - Your website URL (required)
 */

import readline from 'readline';
import Car2dbClient from './car2db-client.js';

const rl = readline.createInterface({
    input: process.stdin,
    output: process.stdout
});

function printSeparator(char = '═', length = 60) {
    console.log(char.repeat(length));
}

function printHeader(text) {
    console.log();
    printSeparator();
    console.log(`  ${text}`);
    printSeparator();
    console.log();
}

function printSubsection(title) {
    console.log(`\n  ${title}`);
    console.log('  ' + '─'.repeat(title.length));
}

function formatTableRow(num, model, trim, years) {
    return `${num.toString().padStart(3)} | ${model.padEnd(18)} | ${trim.padEnd(33)} | ${years}`;
}

function displaySearchResults(results) {
    const items = results.member || [];
    
    if (items.length === 0) {
        console.log('\nNo results found.');
        return [];
    }
    
    const total = results.totalItems || items.length;
    console.log(`\nFound ${total} results:\n`);
    
    // Table header
    printSeparator('─', 75);
    console.log(formatTableRow('#', 'Model', 'Trim', 'Years').replace('  #', ' # '));
    printSeparator('─', 75);
    
    // Table rows
    const displayedItems = [];
    items.forEach((item, idx) => {
        let modelName = `${item.make} ${item.model}`;
        if (item.generation) {
            modelName += ` (${item.generation})`;
        }
        
        const trimName = item.trim;
        const years = `${item.yearFrom}-${item.yearTo}`;
        
        console.log(formatTableRow(idx + 1, modelName.substring(0, 18), trimName.substring(0, 33), years));
        displayedItems.push(item);
    });
    
    printSeparator('─', 75);
    return displayedItems;
}

function displayTrimDetails(trimFull) {
    // Header
    const headerText = `${trimFull.make} > ${trimFull.model} > ${trimFull.generation || 'N/A'} > ${trimFull.trim}`;
    const yearsText = `Years: ${trimFull.yearFrom} — ${trimFull.yearTo}`;
    
    printHeader(`${headerText}\n  ${yearsText}`);
    
    // Create specs map
    const specs = {};
    (trimFull.specifications || []).forEach(spec => {
        specs[spec.specification] = spec;
    });
    
    printSubsection('KEY SPECS');
    
    // Engine
    const engineParts = [];
    if (specs['Engine type']) {
        engineParts.push(specs['Engine type'].value);
    }
    if (specs['Displacement']) {
        engineParts.push(`${specs['Displacement'].value} ${specs['Displacement'].unit}`);
    }
    if (specs['Max power']) {
        engineParts.push(`${specs['Max power'].value} ${specs['Max power'].unit}`);
    }
    
    if (engineParts.length > 0) {
        console.log(`  Engine:        ${engineParts.join(', ')}`);
    }
    
    // Transmission
    if (specs['Transmission'] && specs['Drive type']) {
        console.log(`  Transmission:  ${specs['Transmission'].value}, ${specs['Drive type'].value}`);
    }
    
    // Acceleration
    if (specs['Acceleration 0-100 km/h']) {
        const accel = specs['Acceleration 0-100 km/h'];
        console.log(`  0-100 km/h:    ${accel.value} ${accel.unit}`);
    }
    
    // Fuel
    if (specs['Fuel consumption (combined)']) {
        const fuelCons = specs['Fuel consumption (combined)'];
        const fuelType = specs['Engine type']?.value || '';
        console.log(`  Fuel:          ${fuelType}, ${fuelCons.value} ${fuelCons.unit}`);
    }
    
    // All specifications grouped
    printSubsection('ALL SPECIFICATIONS');
    
    const engineSpecs = [];
    const dimensionSpecs = [];
    const otherSpecs = [];
    
    (trimFull.specifications || []).forEach(spec => {
        const name = spec.specification;
        const value = spec.value;
        const unit = spec.unit;
        
        const specLine = `    • ${name.padEnd(25)} ${value} ${unit}`;
        
        const lowerName = name.toLowerCase();
        if (['engine', 'power', 'torque', 'displacement', 'cylinder', 'fuel', 'transmission', 'acceleration', 'speed'].some(kw => lowerName.includes(kw))) {
            engineSpecs.push(specLine);
        } else if (['length', 'width', 'height', 'wheelbase', 'weight', 'volume', 'capacity'].some(kw => lowerName.includes(kw))) {
            dimensionSpecs.push(specLine);
        } else {
            otherSpecs.push(specLine);
        }
    });
    
    if (engineSpecs.length > 0) {
        console.log('\n  Engine & Performance');
        engineSpecs.slice(0, 10).forEach(line => console.log(line));
    }
    
    if (dimensionSpecs.length > 0) {
        console.log('\n  Dimensions & Weight');
        dimensionSpecs.slice(0, 10).forEach(line => console.log(line));
    }
    
    // Equipments
    const equipments = trimFull.equipments || [];
    if (equipments.length > 0) {
        printSubsection('EQUIPMENTS');
        equipments.forEach((equipment, idx) => {
            const year = equipment.year || 'N/A';
            console.log(`  ${idx + 1}. ${equipment.name} (${year})`);
        });
    }
    
    return equipments;
}

function displayEquipmentOptions(equipmentFull) {
    printHeader(`OPTIONS — ${equipmentFull.name}`);
    
    // Group options by category
    const optionsByCategory = {};
    
    (equipmentFull.options || []).forEach(option => {
        const category = option.optionCategory || 'Other';
        const optionLine = `    ✓ ${option.option}: ${option.value}`;
        
        if (!optionsByCategory[category]) {
            optionsByCategory[category] = [];
        }
        optionsByCategory[category].push(optionLine);
    });
    
    // Display grouped options
    Object.keys(optionsByCategory).sort().forEach(category => {
        const options = optionsByCategory[category];
        console.log(`\n  ${category}`);
        options.slice(0, 15).forEach(optionLine => console.log(optionLine));
        if (options.length > 15) {
            console.log(`    ... and ${options.length - 15} more`);
        }
    });
}

function askQuestion(query) {
    return new Promise(resolve => rl.question(query, resolve));
}

async function main() {
    // Get API credentials from environment
    const apiKey = process.env.CAR2DB_API_KEY;
    const referer = process.env.CAR2DB_REFERER;
    
    if (!apiKey || !referer) {
        console.error('Error: Environment variables CAR2DB_API_KEY and CAR2DB_REFERER must be set.');
        console.error('\nExample:');
        console.error('  export CAR2DB_API_KEY=\'your-api-key-here\'');
        console.error('  export CAR2DB_REFERER=\'https://yourwebsite.com\'');
        process.exit(1);
    }
    
    // Initialize client
    const client = new Car2dbClient({
        apiKey,
        referer
    });
    
    // Get search query
    let query;
    if (process.argv.length > 2) {
        query = process.argv.slice(2).join(' ');
    } else {
        query = await askQuestion('\nEnter search query (e.g., \'BMW X5\'): ');
        query = query.trim();
    }
    
    if (!query) {
        console.log('No query provided. Exiting.');
        rl.close();
        process.exit(0);
    }
    
    try {
        // Search phase
        console.log(`\nSearching for "${query}"...`);
        const results = await client.searchVehicles(query);
        const items = displaySearchResults(results);
        
        if (items.length === 0) {
            rl.close();
            process.exit(0);
        }
        
        while (true) {
            // Get trim selection
            const selection = await askQuestion('\nSelect # for details (or \'q\' to quit): ');
            
            if (['q', 'quit', 'exit', ''].includes(selection.toLowerCase().trim())) {
                console.log('Goodbye!');
                break;
            }
            
            const selectedIdx = parseInt(selection) - 1;
            if (isNaN(selectedIdx) || selectedIdx < 0 || selectedIdx >= items.length) {
                console.log(`Invalid selection. Please enter a number between 1 and ${items.length}.`);
                continue;
            }
            
            const selectedItem = items[selectedIdx];
            const trimId = selectedItem.trimId;
            
            // Get full trim details
            console.log('\nLoading details...');
            const trimFull = await client.getTrimFull(trimId);
            const equipments = displayTrimDetails(trimFull);
            
            if (equipments.length === 0) {
                console.log('\n(No equipment packages available)');
                continue;
            }
            
            // Get equipment selection
            while (true) {
                const equipmentSelection = await askQuestion('\nSelect equipment # for options (or \'q\' to go back): ');
                
                if (['q', 'quit', 'back', ''].includes(equipmentSelection.toLowerCase().trim())) {
                    break;
                }
                
                const equipmentIdx = parseInt(equipmentSelection) - 1;
                if (isNaN(equipmentIdx) || equipmentIdx < 0 || equipmentIdx >= equipments.length) {
                    console.log(`Invalid selection. Please enter a number between 1 and ${equipments.length}.`);
                    continue;
                }
                
                const selectedEquipment = equipments[equipmentIdx];
                const equipmentId = selectedEquipment.id;
                
                // Get full equipment details
                console.log('\nLoading options...');
                const equipmentFull = await client.getEquipmentFull(equipmentId);
                displayEquipmentOptions(equipmentFull);
            }
        }
        
        rl.close();
        
    } catch (error) {
        if (error.name === 'Car2dbApiError') {
            console.error(`\nAPI Error [${error.status}]: ${error.title}`);
            console.error(`Detail: ${error.detail}`);
        } else {
            console.error(`\nError: ${error.message}`);
        }
        rl.close();
        process.exit(1);
    }
}

// Handle Ctrl+C gracefully
process.on('SIGINT', () => {
    console.log('\n\nExiting...');
    rl.close();
    process.exit(0);
});

main();
