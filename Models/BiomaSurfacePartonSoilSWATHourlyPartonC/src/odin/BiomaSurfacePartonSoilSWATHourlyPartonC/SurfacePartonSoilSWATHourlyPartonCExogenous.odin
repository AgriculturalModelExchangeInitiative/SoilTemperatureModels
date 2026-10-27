package biomasurfacepartonsoilswathourlypartonc

Surface_Parton_Soil_Swat_Hourly_Parton_C_Exogenous :: struct {
	air_temperature_minimum: f64, // Minimum daily air temperature [degC]
	day_length: f64, // Length of the day [h]
	global_solar_radiation: f64, // Daily global solar radiation [Mj m-2 d-1]
	air_temperature_maximum: f64, // Maximum daily air temperature [degC]
	volumetric_water_content: [dynamic]f64, // Volumetric soil water content [m3 m-3]
	hour_of_sunset: f64, // Hour of sunset [h]
	hour_of_sunrise: f64, // Hour of sunrise [h]
}

destroy_surface_parton_soil_swat_hourly_parton_c_exogenous :: proc(x: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_Exogenous) {
	delete(x.volumetric_water_content)
}