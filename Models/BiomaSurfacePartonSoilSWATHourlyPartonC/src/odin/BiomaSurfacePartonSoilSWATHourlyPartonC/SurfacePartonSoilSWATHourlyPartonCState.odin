package biomasurfacepartonsoilswathourlypartonc

Surface_Parton_Soil_Swat_Hourly_Parton_C_State :: struct {
	soil_temperature_by_layers: [dynamic]f64, // Soil temperature of each layer [degC]
	heat_capacity: [dynamic]f64, // Volumetric specific heat of soil [MJ m-3]
	thermal_conductivity: [dynamic]f64, // Thermal conductivity of soil layer [W m-1 K-1]
	thermal_diffusivity: [dynamic]f64, // Thermal diffusivity of soil layer [mm s-1]
	soil_temperature_range_by_layers: [dynamic]f64, // Soil temperature range by layers [degC]
	soil_temperature_minimum: [dynamic]f64, // Minimum soil temperature by layers [degC]
	soil_temperature_maximum: [dynamic]f64, // Maximum soil temperature by layers [degC]
	soil_temperature_by_layers_hourly: [dynamic]f64, // Hourly soil temperature by layers [degC]
}

destroy_surface_parton_soil_swat_hourly_parton_c_state :: proc(x: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_State) {
	delete(x.soil_temperature_by_layers)
	delete(x.heat_capacity)
	delete(x.thermal_conductivity)
	delete(x.thermal_diffusivity)
	delete(x.soil_temperature_range_by_layers)
	delete(x.soil_temperature_minimum)
	delete(x.soil_temperature_maximum)
	delete(x.soil_temperature_by_layers_hourly)
}