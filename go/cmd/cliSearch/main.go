package main

import (
	"bufio"
	"fmt"
	"os"
	"strconv"
	"strings"

	car2db "github.com/car2db/api-client-example"
)

func printSeparator(char string, length int) {
	fmt.Println(strings.Repeat(char, length))
}

func printHeader(text string) {
	fmt.Println()
	printSeparator("═", 60)
	fmt.Printf("  %s\n", text)
	printSeparator("═", 60)
	fmt.Println()
}

func printSubsection(title string) {
	fmt.Printf("\n  %s\n", title)
	fmt.Printf("  %s\n", strings.Repeat("─", len(title)))
}

func formatTableRow(num int, model, trim, years string) string {
	if len(model) > 18 {
		model = model[:18]
	}
	if len(trim) > 33 {
		trim = trim[:33]
	}
	return fmt.Sprintf("%3d | %-18s | %-33s | %s", num, model, trim, years)
}

func displaySearchResults(results map[string]interface{}) []map[string]interface{} {
	member, ok := results["member"].([]interface{})
	if !ok || len(member) == 0 {
		fmt.Println("\nNo results found.")
		return nil
	}

	totalItems := int(results["totalItems"].(float64))
	fmt.Printf("\nFound %d results:\n\n", totalItems)

	// Table header
	printSeparator("─", 75)
	fmt.Println(strings.Replace(formatTableRow(0, "Model", "Trim", "Years"), "  0", " # ", 1))
	printSeparator("─", 75)

	// Table rows
	displayedItems := []map[string]interface{}{}
	for idx, item := range member {
		itemMap := item.(map[string]interface{})
		
		make := itemMap["make"].(string)
		model := itemMap["model"].(string)
		generation := ""
		if gen, exists := itemMap["generation"]; exists && gen != nil {
			generation = gen.(string)
		}

		modelName := fmt.Sprintf("%s %s", make, model)
		if generation != "" {
			modelName += fmt.Sprintf(" (%s)", generation)
		}

		trim := itemMap["trim"].(string)
		yearFrom := int(itemMap["yearFrom"].(float64))
		yearTo := int(itemMap["yearTo"].(float64))
		years := fmt.Sprintf("%d-%d", yearFrom, yearTo)

		fmt.Println(formatTableRow(idx+1, modelName, trim, years))
		displayedItems = append(displayedItems, itemMap)
	}

	printSeparator("─", 75)
	return displayedItems
}

func displayTrimDetails(trimFull map[string]interface{}) []map[string]interface{} {
	// Header
	make := trimFull["make"].(string)
	model := trimFull["model"].(string)
	generation := "N/A"
	if gen, exists := trimFull["generation"]; exists && gen != nil {
		generation = gen.(string)
	}
	trim := trimFull["trim"].(string)
	yearFrom := int(trimFull["yearFrom"].(float64))
	yearTo := int(trimFull["yearTo"].(float64))

	headerText := fmt.Sprintf("%s > %s > %s > %s", make, model, generation, trim)
	yearsText := fmt.Sprintf("Years: %d — %d", yearFrom, yearTo)

	printHeader(fmt.Sprintf("%s\n  %s", headerText, yearsText))

	// Create specs map
	specs := make(map[string]map[string]interface{})
	if specifications, ok := trimFull["specifications"].([]interface{}); ok {
		for _, spec := range specifications {
			specMap := spec.(map[string]interface{})
			specName := specMap["specification"].(string)
			specs[specName] = specMap
		}
	}

	printSubsection("KEY SPECS")

	// Engine
	engineParts := []string{}
	if engineType, exists := specs["Engine type"]; exists {
		engineParts = append(engineParts, engineType["value"].(string))
	}
	if displacement, exists := specs["Displacement"]; exists {
		engineParts = append(engineParts, fmt.Sprintf("%s %s", displacement["value"], displacement["unit"]))
	}
	if maxPower, exists := specs["Max power"]; exists {
		engineParts = append(engineParts, fmt.Sprintf("%s %s", maxPower["value"], maxPower["unit"]))
	}

	if len(engineParts) > 0 {
		fmt.Printf("  Engine:        %s\n", strings.Join(engineParts, ", "))
	}

	// Transmission
	if transmission, transExists := specs["Transmission"]; transExists {
		if driveType, driveExists := specs["Drive type"]; driveExists {
			fmt.Printf("  Transmission:  %s, %s\n", transmission["value"], driveType["value"])
		}
	}

	// Acceleration
	if accel, exists := specs["Acceleration 0-100 km/h"]; exists {
		fmt.Printf("  0-100 km/h:    %s %s\n", accel["value"], accel["unit"])
	}

	// Fuel
	if fuelCons, exists := specs["Fuel consumption (combined)"]; exists {
		fuelType := ""
		if engineType, exists := specs["Engine type"]; exists {
			fuelType = engineType["value"].(string)
		}
		fmt.Printf("  Fuel:          %s, %s %s\n", fuelType, fuelCons["value"], fuelCons["unit"])
	}

	// All specifications grouped
	printSubsection("ALL SPECIFICATIONS")

	engineSpecs := []string{}
	dimensionSpecs := []string{}

	if specifications, ok := trimFull["specifications"].([]interface{}); ok {
		for _, spec := range specifications {
			specMap := spec.(map[string]interface{})
			name := specMap["specification"].(string)
			value := specMap["value"].(string)
			unit := specMap["unit"].(string)

			specLine := fmt.Sprintf("    • %-25s %s %s", name, value, unit)

			lowerName := strings.ToLower(name)
			isEngine := strings.Contains(lowerName, "engine") || strings.Contains(lowerName, "power") ||
				strings.Contains(lowerName, "torque") || strings.Contains(lowerName, "fuel") ||
				strings.Contains(lowerName, "transmission") || strings.Contains(lowerName, "acceleration")

			isDimension := strings.Contains(lowerName, "length") || strings.Contains(lowerName, "width") ||
				strings.Contains(lowerName, "height") || strings.Contains(lowerName, "weight") ||
				strings.Contains(lowerName, "wheelbase") || strings.Contains(lowerName, "capacity")

			if isEngine {
				engineSpecs = append(engineSpecs, specLine)
			} else if isDimension {
				dimensionSpecs = append(dimensionSpecs, specLine)
			}
		}
	}

	if len(engineSpecs) > 0 {
		fmt.Println("\n  Engine & Performance")
		for i, line := range engineSpecs {
			if i >= 10 {
				break
			}
			fmt.Println(line)
		}
	}

	if len(dimensionSpecs) > 0 {
		fmt.Println("\n  Dimensions & Weight")
		for i, line := range dimensionSpecs {
			if i >= 10 {
				break
			}
			fmt.Println(line)
		}
	}

	// Equipments
	equipments := []map[string]interface{}{}
	if equipmentsList, ok := trimFull["equipments"].([]interface{}); ok && len(equipmentsList) > 0 {
		printSubsection("EQUIPMENTS")
		for idx, equipment := range equipmentsList {
			equipmentMap := equipment.(map[string]interface{})
			name := equipmentMap["name"].(string)
			year := "N/A"
			if y, exists := equipmentMap["year"]; exists && y != nil {
				year = fmt.Sprintf("%.0f", y.(float64))
			}
			fmt.Printf("  %d. %s (%s)\n", idx+1, name, year)
			equipments = append(equipments, equipmentMap)
		}
	}

	return equipments
}

func displayEquipmentOptions(equipmentFull map[string]interface{}) {
	name := equipmentFull["name"].(string)
	printHeader(fmt.Sprintf("OPTIONS — %s", name))

	// Group options by category
	optionsByCategory := make(map[string][]string)

	if options, ok := equipmentFull["options"].([]interface{}); ok {
		for _, option := range options {
			optionMap := option.(map[string]interface{})
			category := "Other"
			if cat, exists := optionMap["optionCategory"]; exists && cat != nil {
				category = cat.(string)
			}
			optionName := optionMap["option"].(string)
			value := optionMap["value"].(string)
			optionLine := fmt.Sprintf("    ✓ %s: %s", optionName, value)

			optionsByCategory[category] = append(optionsByCategory[category], optionLine)
		}
	}

	// Display grouped options (sorted by category)
	categories := []string{}
	for category := range optionsByCategory {
		categories = append(categories, category)
	}

	for _, category := range categories {
		opts := optionsByCategory[category]
		fmt.Printf("\n  %s\n", category)
		for i, optionLine := range opts {
			if i >= 15 {
				fmt.Printf("    ... and %d more\n", len(opts)-15)
				break
			}
			fmt.Println(optionLine)
		}
	}
}

func getUserInput(reader *bufio.Reader, prompt string) string {
	fmt.Print(prompt)
	input, _ := reader.ReadString('\n')
	return strings.TrimSpace(input)
}

func main() {
	// Get API credentials from environment
	apiKey := os.Getenv("CAR2DB_API_KEY")
	referer := os.Getenv("CAR2DB_REFERER")

	if apiKey == "" || referer == "" {
		fmt.Fprintln(os.Stderr, "Error: Environment variables CAR2DB_API_KEY and CAR2DB_REFERER must be set.")
		fmt.Fprintln(os.Stderr, "\nExample:")
		fmt.Fprintln(os.Stderr, "  export CAR2DB_API_KEY='your-api-key-here'")
		fmt.Fprintln(os.Stderr, "  export CAR2DB_REFERER='https://yourwebsite.com'")
		os.Exit(1)
	}

	// Initialize client
	client := car2db.NewClient(car2db.Config{
		ApiKey:  apiKey,
		Referer: referer,
	})

	reader := bufio.NewReader(os.Stdin)

	// Get search query
	var query string
	if len(os.Args) > 1 {
		query = strings.Join(os.Args[1:], " ")
	} else {
		query = getUserInput(reader, "\nEnter search query (e.g., 'BMW X5'): ")
	}

	if query == "" {
		fmt.Println("No query provided. Exiting.")
		os.Exit(0)
	}

	// Search phase
	fmt.Printf("\nSearching for \"%s\"...\n", query)
	results, err := client.SearchVehicles(query, nil, nil, nil, 1, 25)
	if err != nil {
		if apiErr, ok := err.(*car2db.ApiError); ok {
			fmt.Fprintf(os.Stderr, "\nAPI Error [%d]: %s\n", apiErr.Status, apiErr.Title)
			fmt.Fprintf(os.Stderr, "Detail: %s\n", apiErr.Detail)
		} else {
			fmt.Fprintf(os.Stderr, "\nError: %v\n", err)
		}
		os.Exit(1)
	}

	items := displaySearchResults(results)
	if items == nil {
		os.Exit(0)
	}

	for {
		// Get trim selection
		selection := getUserInput(reader, "\nSelect # for details (or 'q' to quit): ")

		if selection == "q" || selection == "quit" || selection == "exit" || selection == "" {
			fmt.Println("Goodbye!")
			break
		}

		selectedIdx, err := strconv.Atoi(selection)
		if err != nil || selectedIdx < 1 || selectedIdx > len(items) {
			fmt.Printf("Invalid selection. Please enter a number between 1 and %d.\n", len(items))
			continue
		}

		selectedItem := items[selectedIdx-1]
		trimID := int(selectedItem["trimId"].(float64))

		// Get full trim details
		fmt.Println("\nLoading details...")
		trimFull, err := client.GetTrimFull(trimID)
		if err != nil {
			if apiErr, ok := err.(*car2db.ApiError); ok {
				fmt.Fprintf(os.Stderr, "\nAPI Error [%d]: %s\n", apiErr.Status, apiErr.Title)
				fmt.Fprintf(os.Stderr, "Detail: %s\n", apiErr.Detail)
			} else {
				fmt.Fprintf(os.Stderr, "\nError: %v\n", err)
			}
			continue
		}

		equipments := displayTrimDetails(trimFull)

		if len(equipments) == 0 {
			fmt.Println("\n(No equipment packages available)")
			continue
		}

		// Get equipment selection
		for {
			equipmentSelection := getUserInput(reader, "\nSelect equipment # for options (or 'q' to go back): ")

			if equipmentSelection == "q" || equipmentSelection == "quit" || equipmentSelection == "back" || equipmentSelection == "" {
				break
			}

			equipmentIdx, err := strconv.Atoi(equipmentSelection)
			if err != nil || equipmentIdx < 1 || equipmentIdx > len(equipments) {
				fmt.Printf("Invalid selection. Please enter a number between 1 and %d.\n", len(equipments))
				continue
			}

			selectedEquipment := equipments[equipmentIdx-1]
			equipmentID := int(selectedEquipment["id"].(float64))

			// Get full equipment details
			fmt.Println("\nLoading options...")
			equipmentFull, err := client.GetEquipmentFull(equipmentID)
			if err != nil {
				if apiErr, ok := err.(*car2db.ApiError); ok {
					fmt.Fprintf(os.Stderr, "\nAPI Error [%d]: %s\n", apiErr.Status, apiErr.Title)
					fmt.Fprintf(os.Stderr, "Detail: %s\n", apiErr.Detail)
				} else {
					fmt.Fprintf(os.Stderr, "\nError: %v\n", err)
				}
				continue
			}

			displayEquipmentOptions(equipmentFull)
		}
	}
}
