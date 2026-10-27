package biomasurfacepartonsoilswathourlypartonc

import "core:math"
import "core:slice"

// - Name: ThermalConductivitySIMULAT -Version: 001, -Time step: 1
// - Description:
//             * Title: ThermalConductivitySIMULAT model
//             * Authors: simone.bregaglio
//             * Reference: http://bioma.jrc.ec.europa.eu/ontology/JRC_MARS_biophysical_domain.owl
//             * Institution: University Of Milan
//             * ExtendedDescription: Strategy for the calculation of thermal conductivity. Bristow, K.L., Thermal conductivity, in Methods of Soil Analysis. Part 4. Physical Methods, J.H. Dane and G.C. Topp, Editors. 2002, Soil Science Society of America Book Series
//             * ShortDescription: Strategy for the calculation of thermal conductivity
Thermal_Conductivity_Simulat :: struct {
	bulk_density: [dynamic]f64, // Bulk density [t m-3]
	clay: [dynamic]f64, // Clay content of soil layer
}

make_thermal_conductivity_simulat :: proc(allocator := context.allocator) -> (m: Thermal_Conductivity_Simulat) {
	context.allocator = allocator
	return
}

destroy_thermal_conductivity_simulat :: proc(m: ^Thermal_Conductivity_Simulat) {
	delete(m.bulk_density)
	delete(m.clay)
}

thermal_conductivity_simulat_init :: proc(m: ^Thermal_Conductivity_Simulat, s: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_State, s1: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_State, r: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_Rate, a: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_Auxiliary, ex: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_Exogenous, allocator := context.allocator) {
	context.allocator = allocator
	clear(&s.thermal_conductivity)
	resize(&s.thermal_conductivity, len(ex.volumetric_water_content))
	slice.fill(s.thermal_conductivity[:], 0.0)
}

// - inputs:
//             * name: VolumetricWaterContent
//                           ** description : Volumetric soil water content
//                           ** inputtype : variable
//                           ** variablecategory : exogenous
//                           ** datatype : DOUBLEARRAY
//                           ** len :
//                           ** max : 0.8
//                           ** min : 0
//                           ** default : 0.25
//                           ** unit : m3 m-3
//             * name: BulkDensity
//                           ** description : Bulk density
//                           ** inputtype : parameter
//                           ** parametercategory : constant
//                           ** datatype : DOUBLEARRAY
//                           ** len :
//                           ** max : 1.8
//                           ** min : 0.9
//                           ** default : 1.3
//                           ** unit : t m-3
//             * name: Clay
//                           ** description : Clay content of soil layer
//                           ** inputtype : parameter
//                           ** parametercategory : constant
//                           ** datatype : DOUBLEARRAY
//                           ** len :
//                           ** max : 100
//                           ** min : 0
//                           ** default : 0
//                           ** unit :
//             * name: ThermalConductivity
//                           ** description : Thermal conductivity of soil layer
//                           ** inputtype : variable
//                           ** variablecategory : state
//                           ** datatype : DOUBLEARRAY
//                           ** len :
//                           ** max : 8
//                           ** min : 0.025
//                           ** default :
//                           ** unit : W m-1 K-1
// - outputs:
//             * name: ThermalConductivity
//                           ** description : Thermal conductivity of soil layer
//                           ** datatype : DOUBLEARRAY
//                           ** variablecategory : state
//                           ** len :
//                           ** max : 8
//                           ** min : 0.025
//                           ** unit : W m-1 K-1
thermal_conductivity_simulat_calculate_model :: proc(m: ^Thermal_Conductivity_Simulat, s: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_State, s1: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_State, r: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_Rate, a: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_Auxiliary, ex: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_Exogenous, allocator := context.allocator) {
	context.allocator = allocator
	i: int
	aterm: f64
	bterm: f64
	cterm: f64
	dterm: f64
	eterm: f64
	aterm = f64(0)
	bterm = f64(0)
	cterm = f64(0)
	dterm = f64(0)
	eterm = f64(4)
	for i = 0; i < len(ex.volumetric_water_content); i += 1 {
		aterm = 0.65 - 0.78 * m.bulk_density[i] + 0.6 * math.pow(m.bulk_density[i], f64(2))
		bterm = 1.06 * m.bulk_density[i] * ex.volumetric_water_content[i]
		cterm = 1 + 2.6 * math.sqrt(m.clay[i] / 100)
		dterm = 0.03 + 0.1 * math.pow(m.bulk_density[i], f64(2))
		s.thermal_conductivity[i] = aterm + bterm * ex.volumetric_water_content[i] - (aterm - dterm) * math.pow(math.exp(-(cterm * ex.volumetric_water_content[i])), eterm)
	}
}