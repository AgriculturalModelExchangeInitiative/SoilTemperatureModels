package biomasurfacepartonsoilswathourlypartonc

Surface_Parton_Soil_Swat_Hourly_Parton_C_Auxiliary :: struct {
	above_ground_biomass: f64, // Above ground biomass [Kg ha-1]
	sand: [dynamic]f64, // Sand content of soil layer
	organic_matter: [dynamic]f64, // Organic matter content of soil layer
	surface_soil_temperature: f64, // Average surface soil temperature [degC]
	surface_temperature_minimum: f64, // Minimum surface soil temperature
	surface_temperature_maximum: f64, // Maximum surface soil temperature [degC             */]
}

destroy_surface_parton_soil_swat_hourly_parton_c_auxiliary :: proc(x: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_Auxiliary) {
	delete(x.sand)
	delete(x.organic_matter)
}