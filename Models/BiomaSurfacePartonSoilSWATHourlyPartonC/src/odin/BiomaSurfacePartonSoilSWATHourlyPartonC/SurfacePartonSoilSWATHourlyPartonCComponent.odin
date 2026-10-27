package biomasurfacepartonsoilswathourlypartonc

// - Name: SurfacePartonSoilSWATHourlyPartonC -Version: 001, -Time step: 1
// - Description:
//             * Title: SurfacePartonSoilSWATHourlyPartonC model
//             * Authors: simone.bregaglio@unimi.it
//             * Reference: ('http://bioma.jrc.ec.europa.eu/ontology/JRC_MARS_biophysical_domain.owl',)
//             * Institution: Universiy Of Milan
//             * ExtendedDescription: Composite strategy for the calculation of surface temperature with Parton's method and soil temperature with SWAT method. See also references of the associated strategies.
//             * ShortDescription: None
Surface_Parton_Soil_Swat_Hourly_Parton_C_Component :: struct {
	surface_temperature_parton: Surface_Temperature_Parton,
	soil_temperature_swat: Soil_Temperature_Swat,
	volumetric_heat_capacity_kluitenberg: Volumetric_Heat_Capacity_Kluitenberg,
	thermal_conductivity_simulat: Thermal_Conductivity_Simulat,
	thermal_diffu: Thermal_Diffu,
	range_of_soil_temperatures_daycent: Range_Of_Soil_Temperatures_Daycent,
	hourly_soil_temperatures_parton_logan: Hourly_Soil_Temperatures_Parton_Logan,
}

make_surface_parton_soil_swat_hourly_parton_c_component :: proc(allocator := context.allocator) -> (c: Surface_Parton_Soil_Swat_Hourly_Parton_C_Component) {
	context.allocator = allocator
	c.surface_temperature_parton = make_surface_temperature_parton()
	c.soil_temperature_swat = make_soil_temperature_swat()
	c.volumetric_heat_capacity_kluitenberg = make_volumetric_heat_capacity_kluitenberg()
	c.thermal_conductivity_simulat = make_thermal_conductivity_simulat()
	c.thermal_diffu = make_thermal_diffu()
	c.range_of_soil_temperatures_daycent = make_range_of_soil_temperatures_daycent()
	c.hourly_soil_temperatures_parton_logan = make_hourly_soil_temperatures_parton_logan()
	return
}

destroy_surface_parton_soil_swat_hourly_parton_c_component :: proc(c: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_Component) {
	destroy_surface_temperature_parton(&c.surface_temperature_parton)
	destroy_soil_temperature_swat(&c.soil_temperature_swat)
	destroy_volumetric_heat_capacity_kluitenberg(&c.volumetric_heat_capacity_kluitenberg)
	destroy_thermal_conductivity_simulat(&c.thermal_conductivity_simulat)
	destroy_thermal_diffu(&c.thermal_diffu)
	destroy_range_of_soil_temperatures_daycent(&c.range_of_soil_temperatures_daycent)
	destroy_hourly_soil_temperatures_parton_logan(&c.hourly_soil_temperatures_parton_logan)
}

surface_parton_soil_swat_hourly_parton_c_component_set_soil_profile_depth :: proc(c: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_Component, value: f64) {
	c.soil_temperature_swat.soil_profile_depth = value
}

surface_parton_soil_swat_hourly_parton_c_component_set_lag_coefficient :: proc(c: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_Component, value: f64) {
	c.soil_temperature_swat.lag_coefficient = value
}

surface_parton_soil_swat_hourly_parton_c_component_set_air_temperature_annual_average :: proc(c: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_Component, value: f64) {
	c.soil_temperature_swat.air_temperature_annual_average = value
}

surface_parton_soil_swat_hourly_parton_c_component_set_layer_thickness :: proc(c: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_Component, value: []f64, allocator := context.allocator) {
	context.allocator = allocator
	resize(&c.soil_temperature_swat.layer_thickness, len(value))
	copy(c.soil_temperature_swat.layer_thickness[:], value)
	resize(&c.range_of_soil_temperatures_daycent.layer_thickness, len(value))
	copy(c.range_of_soil_temperatures_daycent.layer_thickness[:], value)
}

surface_parton_soil_swat_hourly_parton_c_component_set_bulk_density :: proc(c: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_Component, value: []f64, allocator := context.allocator) {
	context.allocator = allocator
	resize(&c.soil_temperature_swat.bulk_density, len(value))
	copy(c.soil_temperature_swat.bulk_density[:], value)
	resize(&c.volumetric_heat_capacity_kluitenberg.bulk_density, len(value))
	copy(c.volumetric_heat_capacity_kluitenberg.bulk_density[:], value)
	resize(&c.thermal_conductivity_simulat.bulk_density, len(value))
	copy(c.thermal_conductivity_simulat.bulk_density[:], value)
}

surface_parton_soil_swat_hourly_parton_c_component_set_silt :: proc(c: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_Component, value: []f64, allocator := context.allocator) {
	context.allocator = allocator
	resize(&c.volumetric_heat_capacity_kluitenberg.silt, len(value))
	copy(c.volumetric_heat_capacity_kluitenberg.silt[:], value)
}

surface_parton_soil_swat_hourly_parton_c_component_set_clay :: proc(c: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_Component, value: []f64, allocator := context.allocator) {
	context.allocator = allocator
	resize(&c.volumetric_heat_capacity_kluitenberg.clay, len(value))
	copy(c.volumetric_heat_capacity_kluitenberg.clay[:], value)
	resize(&c.thermal_conductivity_simulat.clay, len(value))
	copy(c.thermal_conductivity_simulat.clay[:], value)
}

surface_parton_soil_swat_hourly_parton_c_component_set_layers_number :: proc(c: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_Component, value: int) {
	c.thermal_diffu.layers_number = value
}

surface_parton_soil_swat_hourly_parton_c_component_calculate_model :: proc(c: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_Component, s: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_State, s1: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_State, r: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_Rate, a: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_Auxiliary, ex: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_Exogenous, allocator := context.allocator) {
	context.allocator = allocator
	surface_temperature_parton_calculate_model(&c.surface_temperature_parton, s, s1, r, a, ex)
	soil_temperature_swat_calculate_model(&c.soil_temperature_swat, s, s1, r, a, ex)
	volumetric_heat_capacity_kluitenberg_calculate_model(&c.volumetric_heat_capacity_kluitenberg, s, s1, r, a, ex)
	thermal_conductivity_simulat_calculate_model(&c.thermal_conductivity_simulat, s, s1, r, a, ex)
	thermal_diffu_calculate_model(&c.thermal_diffu, s, s1, r, a, ex)
	range_of_soil_temperatures_daycent_calculate_model(&c.range_of_soil_temperatures_daycent, s, s1, r, a, ex)
	hourly_soil_temperatures_parton_logan_calculate_model(&c.hourly_soil_temperatures_parton_logan, s, s1, r, a, ex)
}

surface_parton_soil_swat_hourly_parton_c_component_init :: proc(c: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_Component, s: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_State, s1: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_State, r: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_Rate, a: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_Auxiliary, ex: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_Exogenous, allocator := context.allocator) {
	context.allocator = allocator
	soil_temperature_swat_init(&c.soil_temperature_swat, s, s1, r, a, ex)
	thermal_conductivity_simulat_init(&c.thermal_conductivity_simulat, s, s1, r, a, ex)
	range_of_soil_temperatures_daycent_init(&c.range_of_soil_temperatures_daycent, s, s1, r, a, ex)
}