#!/usr/bin/env python3
"""
Car2DB API CLI Search Tool

Interactive command-line interface for searching and exploring vehicle data.

Usage:
    python3 cli_search.py "BMW X5"
    # or run without arguments for interactive mode
    python3 cli_search.py

Environment variables:
    CAR2DB_API_KEY - Your Car2DB API key (required)
    CAR2DB_REFERER - Your website URL (required)
"""

import os
import sys
from typing import List, Dict, Any
from car2db_client import Car2dbClient, Car2dbApiError


def print_separator(char="═", length=60):
    """Print a separator line"""
    print(char * length)


def print_header(text: str):
    """Print a formatted header"""
    print()
    print_separator()
    print(f"  {text}")
    print_separator()
    print()


def print_subsection(title: str):
    """Print a subsection title"""
    print(f"\n  {title}")
    print("  " + "─" * (len(title)))


def format_table_row(num: int, model: str, trim: str, years: str) -> str:
    """Format a row for the results table"""
    return f"{num:3d} | {model:18s} | {trim:33s} | {years}"


def display_search_results(results: Dict[str, Any]) -> List[Dict[str, Any]]:
    """Display search results in a table format"""
    items = results.get('member', [])
    
    if not items:
        print("\nNo results found.")
        return []
    
    total = results.get('totalItems', len(items))
    print(f"\nFound {total} results:\n")
    
    # Table header
    print_separator("─", 75)
    print(format_table_row(0, "Model", "Trim", "Years").replace("  0", " # "))
    print_separator("─", 75)
    
    # Table rows
    displayed_items = []
    for idx, item in enumerate(items, 1):
        model_name = f"{item['make']} {item['model']}"
        if item.get('generation'):
            model_name += f" ({item['generation']})"
        
        trim_name = item['trim']
        years = f"{item['yearFrom']}-{item['yearTo']}"
        
        print(format_table_row(idx, model_name[:18], trim_name[:33], years))
        displayed_items.append(item)
    
    print_separator("─", 75)
    return displayed_items


def display_trim_details(trim_full: Dict[str, Any]):
    """Display detailed trim information"""
    # Header
    header_text = f"{trim_full['make']} > {trim_full['model']} > {trim_full.get('generation', 'N/A')} > {trim_full['trim']}"
    years_text = f"Years: {trim_full['yearFrom']} — {trim_full['yearTo']}"
    
    print_header(f"{header_text}\n  {years_text}")
    
    # Key specs
    specs = {item['specification']: item for item in trim_full.get('specifications', [])}
    
    print_subsection("KEY SPECS")
    
    # Find key specs
    engine_parts = []
    if 'Engine type' in specs:
        engine_parts.append(specs['Engine type']['value'])
    if 'Displacement' in specs:
        engine_parts.append(f"{specs['Displacement']['value']} {specs['Displacement']['unit']}")
    if 'Max power' in specs:
        engine_parts.append(f"{specs['Max power']['value']} {specs['Max power']['unit']}")
    
    if engine_parts:
        print(f"  Engine:        {', '.join(engine_parts)}")
    
    if 'Transmission' in specs and 'Drive type' in specs:
        trans = specs['Transmission']['value']
        drive = specs['Drive type']['value']
        print(f"  Transmission:  {trans}, {drive}")
    
    if 'Acceleration 0-100 km/h' in specs:
        accel = specs['Acceleration 0-100 km/h']
        print(f"  0-100 km/h:    {accel['value']} {accel['unit']}")
    
    if 'Fuel consumption (combined)' in specs:
        fuel_cons = specs['Fuel consumption (combined)']
        fuel_type = specs.get('Engine type', {}).get('value', '')
        print(f"  Fuel:          {fuel_type}, {fuel_cons['value']} {fuel_cons['unit']}")
    
    # All specifications grouped
    print_subsection("ALL SPECIFICATIONS")
    
    # Group by category (simple heuristic)
    engine_specs = []
    dimension_specs = []
    other_specs = []
    
    for spec in trim_full.get('specifications', []):
        name = spec['specification']
        value = spec['value']
        unit = spec['unit']
        
        spec_line = f"    • {name:25s} {value} {unit}"
        
        if any(keyword in name.lower() for keyword in ['engine', 'power', 'torque', 'displacement', 'cylinder', 'fuel', 'transmission', 'acceleration', 'speed']):
            engine_specs.append(spec_line)
        elif any(keyword in name.lower() for keyword in ['length', 'width', 'height', 'wheelbase', 'weight', 'volume', 'capacity']):
            dimension_specs.append(spec_line)
        else:
            other_specs.append(spec_line)
    
    if engine_specs:
        print("\n  Engine & Performance")
        for line in engine_specs[:10]:  # Limit to 10 to avoid clutter
            print(line)
    
    if dimension_specs:
        print("\n  Dimensions & Weight")
        for line in dimension_specs[:10]:
            print(line)
    
    # Equipments
    equipments = trim_full.get('equipments', [])
    if equipments:
        print_subsection("EQUIPMENTS")
        for idx, equipment in enumerate(equipments, 1):
            year = equipment.get('year', 'N/A')
            print(f"  {idx}. {equipment['name']} ({year})")
    
    return equipments


def display_equipment_options(equipment_full: Dict[str, Any]):
    """Display equipment options"""
    print_header(f"OPTIONS — {equipment_full['name']}")
    
    # Group options by category (if available)
    options_by_category: Dict[str, List[str]] = {}
    
    for option in equipment_full.get('options', []):
        category = option.get('optionCategory', 'Other')
        option_line = f"    ✓ {option['option']}: {option['value']}"
        
        if category not in options_by_category:
            options_by_category[category] = []
        options_by_category[category].append(option_line)
    
    # Display grouped options
    for category, options in sorted(options_by_category.items()):
        print(f"\n  {category}")
        for option_line in options[:15]:  # Limit to avoid clutter
            print(option_line)
        if len(options) > 15:
            print(f"    ... and {len(options) - 15} more")


def get_user_input(prompt: str) -> str:
    """Get user input with prompt"""
    try:
        return input(prompt).strip()
    except (EOFError, KeyboardInterrupt):
        print("\n\nExiting...")
        sys.exit(0)


def main():
    """Main CLI application"""
    # Get API credentials from environment
    api_key = os.getenv('CAR2DB_API_KEY')
    referer = os.getenv('CAR2DB_REFERER')
    
    if not api_key or not referer:
        print("Error: Environment variables CAR2DB_API_KEY and CAR2DB_REFERER must be set.")
        print("\nExample:")
        print("  export CAR2DB_API_KEY='your-api-key-here'")
        print("  export CAR2DB_REFERER='https://yourwebsite.com'")
        sys.exit(1)
    
    # Initialize client
    client = Car2dbClient(api_key=api_key, referer=referer)
    
    # Get search query
    if len(sys.argv) > 1:
        query = ' '.join(sys.argv[1:])
    else:
        query = get_user_input("\nEnter search query (e.g., 'BMW X5'): ")
    
    if not query:
        print("No query provided. Exiting.")
        sys.exit(0)
    
    try:
        # Search phase
        print(f"\nSearching for \"{query}\"...")
        results = client.search_vehicles(query)
        items = display_search_results(results)
        
        if not items:
            sys.exit(0)
        
        while True:
            # Get trim selection
            selection = get_user_input("\nSelect # for details (or 'q' to quit): ")
            
            if selection.lower() in ('q', 'quit', 'exit', ''):
                print("Goodbye!")
                break
            
            try:
                selected_idx = int(selection) - 1
                if selected_idx < 0 or selected_idx >= len(items):
                    print(f"Invalid selection. Please enter a number between 1 and {len(items)}.")
                    continue
            except ValueError:
                print("Invalid input. Please enter a number or 'q' to quit.")
                continue
            
            selected_item = items[selected_idx]
            trim_id = selected_item['trimId']
            
            # Get full trim details
            print(f"\nLoading details...")
            trim_full = client.get_trim_full(trim_id)
            equipments = display_trim_details(trim_full)
            
            if not equipments:
                print("\n(No equipment packages available)")
                continue
            
            # Get equipment selection
            while True:
                equipment_selection = get_user_input("\nSelect equipment # for options (or 'q' to go back): ")
                
                if equipment_selection.lower() in ('q', 'quit', 'back', ''):
                    break
                
                try:
                    equipment_idx = int(equipment_selection) - 1
                    if equipment_idx < 0 or equipment_idx >= len(equipments):
                        print(f"Invalid selection. Please enter a number between 1 and {len(equipments)}.")
                        continue
                except ValueError:
                    print("Invalid input. Please enter a number or 'q' to go back.")
                    continue
                
                selected_equipment = equipments[equipment_idx]
                equipment_id = selected_equipment['id']
                
                # Get full equipment details
                print(f"\nLoading options...")
                equipment_full = client.get_equipment_full(equipment_id)
                display_equipment_options(equipment_full)
    
    except Car2dbApiError as e:
        print(f"\nAPI Error [{e.status}]: {e.title}")
        print(f"Detail: {e.detail}")
        sys.exit(1)
    except Exception as e:
        print(f"\nError: {e}")
        sys.exit(1)


if __name__ == '__main__':
    main()
