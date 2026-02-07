#!/usr/bin/env php
<?php

declare(strict_types=1);

/**
 * Car2DB API CLI Search Tool
 *
 * Interactive command-line interface for searching and exploring vehicle data.
 *
 * Usage:
 *   php cli_search.php "BMW X5"
 *   # or run without arguments for interactive mode
 *   php cli_search.php
 *
 * Environment variables:
 *   CAR2DB_API_KEY - Your Car2DB API key (required)
 *   CAR2DB_REFERER - Your website URL (required)
 */

require_once __DIR__ . '/Car2dbClient.php';

use Car2db\Car2dbClient;
use Car2db\Car2dbApiException;

function printSeparator(string $char = '═', int $length = 60): void
{
    echo str_repeat($char, $length) . "\n";
}

function printHeader(string $text): void
{
    echo "\n";
    printSeparator();
    echo "  {$text}\n";
    printSeparator();
    echo "\n";
}

function printSubsection(string $title): void
{
    echo "\n  {$title}\n";
    echo "  " . str_repeat('─', strlen($title)) . "\n";
}

function formatTableRow(int $num, string $model, string $trim, string $years): string
{
    return sprintf("%3d | %-18s | %-33s | %s", $num, substr($model, 0, 18), substr($trim, 0, 33), $years);
}

/**
 * @param array<string, mixed> $results
 * @return array<int, array<string, mixed>>
 */
function displaySearchResults(array $results): array
{
    $items = $results['member'] ?? [];
    
    if (empty($items)) {
        echo "\nNo results found.\n";
        return [];
    }
    
    $total = $results['totalItems'] ?? count($items);
    echo "\nFound {$total} results:\n\n";
    
    // Table header
    printSeparator('─', 75);
    echo str_replace('  0', ' # ', formatTableRow(0, 'Model', 'Trim', 'Years')) . "\n";
    printSeparator('─', 75);
    
    // Table rows
    $displayedItems = [];
    foreach ($items as $idx => $item) {
        $modelName = "{$item['make']} {$item['model']}";
        if (!empty($item['generation'])) {
            $modelName .= " ({$item['generation']})";
        }
        
        $trimName = $item['trim'];
        $years = "{$item['yearFrom']}-{$item['yearTo']}";
        
        echo formatTableRow($idx + 1, $modelName, $trimName, $years) . "\n";
        $displayedItems[] = $item;
    }
    
    printSeparator('─', 75);
    return $displayedItems;
}

/**
 * @param array<string, mixed> $trimFull
 * @return array<int, array<string, mixed>>
 */
function displayTrimDetails(array $trimFull): array
{
    // Header
    $headerText = "{$trimFull['make']} > {$trimFull['model']} > " . ($trimFull['generation'] ?? 'N/A') . " > {$trimFull['trim']}";
    $yearsText = "Years: {$trimFull['yearFrom']} — {$trimFull['yearTo']}";
    
    printHeader("{$headerText}\n  {$yearsText}");
    
    // Create specs map
    $specs = [];
    foreach ($trimFull['specifications'] ?? [] as $spec) {
        $specs[$spec['specification']] = $spec;
    }
    
    printSubsection('KEY SPECS');
    
    // Engine
    $engineParts = [];
    if (isset($specs['Engine type'])) {
        $engineParts[] = $specs['Engine type']['value'];
    }
    if (isset($specs['Displacement'])) {
        $engineParts[] = "{$specs['Displacement']['value']} {$specs['Displacement']['unit']}";
    }
    if (isset($specs['Max power'])) {
        $engineParts[] = "{$specs['Max power']['value']} {$specs['Max power']['unit']}";
    }
    
    if (!empty($engineParts)) {
        echo "  Engine:        " . implode(', ', $engineParts) . "\n";
    }
    
    // Transmission
    if (isset($specs['Transmission']) && isset($specs['Drive type'])) {
        echo "  Transmission:  {$specs['Transmission']['value']}, {$specs['Drive type']['value']}\n";
    }
    
    // Acceleration
    if (isset($specs['Acceleration 0-100 km/h'])) {
        $accel = $specs['Acceleration 0-100 km/h'];
        echo "  0-100 km/h:    {$accel['value']} {$accel['unit']}\n";
    }
    
    // Fuel
    if (isset($specs['Fuel consumption (combined)'])) {
        $fuelCons = $specs['Fuel consumption (combined)'];
        $fuelType = $specs['Engine type']['value'] ?? '';
        echo "  Fuel:          {$fuelType}, {$fuelCons['value']} {$fuelCons['unit']}\n";
    }
    
    // All specifications grouped
    printSubsection('ALL SPECIFICATIONS');
    
    $engineSpecs = [];
    $dimensionSpecs = [];
    $otherSpecs = [];
    
    foreach ($trimFull['specifications'] ?? [] as $spec) {
        $name = $spec['specification'];
        $value = $spec['value'];
        $unit = $spec['unit'];
        
        $specLine = "    • " . str_pad($name, 25) . " {$value} {$unit}";
        
        $lowerName = strtolower($name);
        $engineKeywords = ['engine', 'power', 'torque', 'displacement', 'cylinder', 'fuel', 'transmission', 'acceleration', 'speed'];
        $dimensionKeywords = ['length', 'width', 'height', 'wheelbase', 'weight', 'volume', 'capacity'];
        
        $isEngine = false;
        foreach ($engineKeywords as $kw) {
            if (str_contains($lowerName, $kw)) {
                $isEngine = true;
                break;
            }
        }
        
        $isDimension = false;
        foreach ($dimensionKeywords as $kw) {
            if (str_contains($lowerName, $kw)) {
                $isDimension = true;
                break;
            }
        }
        
        if ($isEngine) {
            $engineSpecs[] = $specLine;
        } elseif ($isDimension) {
            $dimensionSpecs[] = $specLine;
        } else {
            $otherSpecs[] = $specLine;
        }
    }
    
    if (!empty($engineSpecs)) {
        echo "\n  Engine & Performance\n";
        foreach (array_slice($engineSpecs, 0, 10) as $line) {
            echo $line . "\n";
        }
    }
    
    if (!empty($dimensionSpecs)) {
        echo "\n  Dimensions & Weight\n";
        foreach (array_slice($dimensionSpecs, 0, 10) as $line) {
            echo $line . "\n";
        }
    }
    
    // Equipments
    $equipments = $trimFull['equipments'] ?? [];
    if (!empty($equipments)) {
        printSubsection('EQUIPMENTS');
        foreach ($equipments as $idx => $equipment) {
            $year = $equipment['year'] ?? 'N/A';
            $num = $idx + 1;
            echo "  {$num}. {$equipment['name']} ({$year})\n";
        }
    }
    
    return $equipments;
}

/**
 * @param array<string, mixed> $equipmentFull
 */
function displayEquipmentOptions(array $equipmentFull): void
{
    printHeader("OPTIONS — {$equipmentFull['name']}");
    
    // Group options by category
    $optionsByCategory = [];
    
    foreach ($equipmentFull['options'] ?? [] as $option) {
        $category = $option['optionCategory'] ?? 'Other';
        $optionLine = "    ✓ {$option['option']}: {$option['value']}";
        
        if (!isset($optionsByCategory[$category])) {
            $optionsByCategory[$category] = [];
        }
        $optionsByCategory[$category][] = $optionLine;
    }
    
    // Display grouped options
    ksort($optionsByCategory);
    foreach ($optionsByCategory as $category => $options) {
        echo "\n  {$category}\n";
        foreach (array_slice($options, 0, 15) as $optionLine) {
            echo $optionLine . "\n";
        }
        if (count($options) > 15) {
            $more = count($options) - 15;
            echo "    ... and {$more} more\n";
        }
    }
}

function getUserInput(string $prompt): string
{
    echo $prompt;
    $handle = fopen('php://stdin', 'r');
    if ($handle === false) {
        return '';
    }
    $line = fgets($handle);
    fclose($handle);
    return trim($line ?: '');
}

function main(): void
{
    // Get API credentials from environment
    $apiKey = getenv('CAR2DB_API_KEY');
    $referer = getenv('CAR2DB_REFERER');
    
    if ($apiKey === false || $referer === false || $apiKey === '' || $referer === '') {
        fwrite(STDERR, "Error: Environment variables CAR2DB_API_KEY and CAR2DB_REFERER must be set.\n");
        fwrite(STDERR, "\nExample:\n");
        fwrite(STDERR, "  export CAR2DB_API_KEY='your-api-key-here'\n");
        fwrite(STDERR, "  export CAR2DB_REFERER='https://yourwebsite.com'\n");
        exit(1);
    }
    
    // Initialize client
    $client = new Car2dbClient(
        apiKey: $apiKey,
        referer: $referer
    );
    
    // Get search query
    global $argv;
    if (count($argv) > 1) {
        $query = implode(' ', array_slice($argv, 1));
    } else {
        $query = getUserInput("\nEnter search query (e.g., 'BMW X5'): ");
    }
    
    if ($query === '') {
        echo "No query provided. Exiting.\n";
        exit(0);
    }
    
    try {
        // Search phase
        echo "\nSearching for \"{$query}\"...\n";
        $results = $client->searchVehicles($query);
        $items = displaySearchResults($results);
        
        if (empty($items)) {
            exit(0);
        }
        
        while (true) {
            // Get trim selection
            $selection = getUserInput("\nSelect # for details (or 'q' to quit): ");
            
            if (in_array(strtolower($selection), ['q', 'quit', 'exit', ''], true)) {
                echo "Goodbye!\n";
                break;
            }
            
            $selectedIdx = (int)$selection - 1;
            if ($selectedIdx < 0 || $selectedIdx >= count($items)) {
                echo "Invalid selection. Please enter a number between 1 and " . count($items) . ".\n";
                continue;
            }
            
            $selectedItem = $items[$selectedIdx];
            $trimId = $selectedItem['trimId'];
            
            // Get full trim details
            echo "\nLoading details...\n";
            $trimFull = $client->getTrimFull($trimId);
            $equipments = displayTrimDetails($trimFull);
            
            if (empty($equipments)) {
                echo "\n(No equipment packages available)\n";
                continue;
            }
            
            // Get equipment selection
            while (true) {
                $equipmentSelection = getUserInput("\nSelect equipment # for options (or 'q' to go back): ");
                
                if (in_array(strtolower($equipmentSelection), ['q', 'quit', 'back', ''], true)) {
                    break;
                }
                
                $equipmentIdx = (int)$equipmentSelection - 1;
                if ($equipmentIdx < 0 || $equipmentIdx >= count($equipments)) {
                    echo "Invalid selection. Please enter a number between 1 and " . count($equipments) . ".\n";
                    continue;
                }
                
                $selectedEquipment = $equipments[$equipmentIdx];
                $equipmentId = $selectedEquipment['id'];
                
                // Get full equipment details
                echo "\nLoading options...\n";
                $equipmentFull = $client->getEquipmentFull($equipmentId);
                displayEquipmentOptions($equipmentFull);
            }
        }
        
    } catch (Car2dbApiException $e) {
        fwrite(STDERR, "\nAPI Error [{$e->status}]: {$e->title}\n");
        fwrite(STDERR, "Detail: {$e->detail}\n");
        exit(1);
    } catch (Exception $e) {
        fwrite(STDERR, "\nError: {$e->getMessage()}\n");
        exit(1);
    }
}

main();
