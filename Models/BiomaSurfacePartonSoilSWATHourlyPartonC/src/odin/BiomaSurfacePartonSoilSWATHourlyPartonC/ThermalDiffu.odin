package biomasurfacepartonsoilswathourlypartonc

// - Name: ThermalDiffu -Version: 001, -Time step: 1
// - Description:
//             * Title: ThermalDiffu model
//             * Authors: simone.bregaglio
//             * Reference: http://bioma.jrc.ec.europa.eu/ontology/JRC_MARS_biophysical_domain.owl
//             * Institution: University Of Milan
//             * ExtendedDescription: Strategy for the calculation of thermal diffusitivity. Bristow, K.L., Thermal conductivity, in Methods of Soil Analysis. Part 4. Physical Methods, J.H. Dane and G.C. Topp, Editors. 2002, Soil Science Society of America Book Series
//             * ShortDescription: Strategy for the calculation of thermal diffusitivity
Thermal_Diffu :: struct {
	layers_number: int, // Number of layersl [dimensionless]
}

make_thermal_diffu :: proc(allocator := context.allocator) -> (m: Thermal_Diffu) {
	context.allocator = allocator
	m.layers_number = 10
	return
}

destroy_thermal_diffu :: proc(m: ^Thermal_Diffu) {
}

// - inputs:
//             * name: ThermalDiffusivity
//                           ** description : Thermal diffusivity of soil layer
//                           ** inputtype : variable
//                           ** variablecategory : state
//                           ** datatype : DOUBLEARRAY
//                           ** len :
//                           ** max : 1
//                           ** min : 0
//                           ** default : 0.0025
//                           ** unit : mm s-1
//             * name: ThermalConductivity
//                           ** description : Thermal conductivity of soil layer
//                           ** inputtype : variable
//                           ** variablecategory : auxiliary
//                           ** datatype : DOUBLEARRAY
//                           ** len :
//                           ** max : 8
//                           ** min : 0.025
//                           ** default : 1
//                           ** unit : W m-1 K-1
//             * name: HeatCapacity
//                           ** description : Volumetric specific heat of soil
//                           ** inputtype : variable
//                           ** variablecategory : auxiliary
//                           ** datatype : DOUBLEARRAY
//                           ** len :
//                           ** max : 300
//                           ** min : 0
//                           ** default : 20
//                           ** unit : MJ m-3
//             * name: layersNumber
//                           ** description : Number of layersl
//                           ** inputtype : parameter
//                           ** parametercategory : constant
//                           ** datatype : INT
//                           ** max : 300
//                           ** min : 0
//                           ** default : 10
//                           ** unit : dimensionless
// - outputs:
//             * name: ThermalDiffusivity
//                           ** description : Thermal diffusivity of soil layer
//                           ** datatype : DOUBLEARRAY
//                           ** variablecategory : state
//                           ** len :
//                           ** max : 1
//                           ** min : 0
//                           ** unit : mm s-1
thermal_diffu_calculate_model :: proc(m: ^Thermal_Diffu, s: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_State, s1: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_State, r: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_Rate, a: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_Auxiliary, ex: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_Exogenous, allocator := context.allocator) {
	context.allocator = allocator
	i: int
	for i = 0; i < m.layers_number; i += 1 {
		s.thermal_diffusivity[i] = s.thermal_conductivity[i] / s.heat_capacity[i] / 100
	}
}