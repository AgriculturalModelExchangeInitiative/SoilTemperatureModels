package biomasurfacepartonsoilswathourlypartonc

// - Name: VolumetricHeatCapacityKluitenberg -Version: 001, -Time step: 1
// - Description:
//             * Title: VolumetricHeatCapacityKluitenberg model
//             * Authors: simone.bregaglio
//             * Reference: http://bioma.jrc.ec.europa.eu/ontology/JRC_MARS_biophysical_domain.owl
//             * Institution: University Of Milan
//             * ExtendedDescription: Strategy for the calculation of soil thermal diffusivity. Reference: J.M.H.Hendrickx, H. Xie, B. Borchers, J.B.J. Harrison, 2008. Global Prediction of Thermal Soil Regimes. SPIE Proceedings Volume 6953 Detection and Sensing of Mines, Explosive Objects, and Obscured Targets XIII.
//             * ShortDescription: Strategy for the calculation of volumetric heat capacity. Kluitenberg, G.J., Heat capacity and specific heat, in Methods of Soil Analysis. Part 4. Physical Methods, J.H. Dane and G.C. Topp, Editors. 2002, Soil Science Society of America Book Series
Volumetric_Heat_Capacity_Kluitenberg :: struct {
	bulk_density: [dynamic]f64, // Bulk density [t m-3]
	clay: [dynamic]f64, // Clay content of soil layer
	silt: [dynamic]f64, // Silt content of soil layer
}

make_volumetric_heat_capacity_kluitenberg :: proc(allocator := context.allocator) -> (m: Volumetric_Heat_Capacity_Kluitenberg) {
	context.allocator = allocator
	return
}

destroy_volumetric_heat_capacity_kluitenberg :: proc(m: ^Volumetric_Heat_Capacity_Kluitenberg) {
	delete(m.bulk_density)
	delete(m.clay)
	delete(m.silt)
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
//             * name: Sand
//                           ** description : Sand content of soil layer
//                           ** inputtype : variable
//                           ** variablecategory : auxiliary
//                           ** datatype : DOUBLEARRAY
//                           ** len :
//                           ** max : 100
//                           ** min : 0
//                           ** default : 30
//                           ** unit :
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
//             * name: OrganicMatter
//                           ** description : Organic matter content of soil layer
//                           ** inputtype : variable
//                           ** variablecategory : auxiliary
//                           ** datatype : DOUBLEARRAY
//                           ** len :
//                           ** max : 20
//                           ** min : 0
//                           ** default : 1.5
//                           ** unit :
//             * name: HeatCapacity
//                           ** description : Volumetric specific heat of soil
//                           ** inputtype : variable
//                           ** variablecategory : state
//                           ** datatype : DOUBLEARRAY
//                           ** len :
//                           ** max : 300
//                           ** min : 0
//                           ** default : 20
//                           ** unit : MJ m-3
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
//             * name: Silt
//                           ** description : Silt content of soil layer
//                           ** inputtype : parameter
//                           ** parametercategory : constant
//                           ** datatype : DOUBLEARRAY
//                           ** len :
//                           ** max : 100
//                           ** min : 0
//                           ** default : 20
//                           ** unit :
// - outputs:
//             * name: HeatCapacity
//                           ** description : Volumetric specific heat of soil
//                           ** datatype : DOUBLEARRAY
//                           ** variablecategory : state
//                           ** len :
//                           ** max : 300
//                           ** min : 0
//                           ** unit : MJ m-3
volumetric_heat_capacity_kluitenberg_calculate_model :: proc(m: ^Volumetric_Heat_Capacity_Kluitenberg, s: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_State, s1: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_State, r: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_Rate, a: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_Auxiliary, ex: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_Exogenous, allocator := context.allocator) {
	context.allocator = allocator
	i: int
	sand_fraction: f64
	silt_fraction: f64
	clay_fraction: f64
	fraction_minerals: f64
	organic_matter_fraction: f64
	sand_fraction = f64(0)
	silt_fraction = f64(0)
	clay_fraction = f64(0)
	fraction_minerals = f64(0)
	organic_matter_fraction = f64(0)
	for i = 0; i < len(s.heat_capacity); i += 1 {
		sand_fraction = a.sand[i] / (a.sand[i] + m.silt[i] + m.clay[i] + a.organic_matter[i])
		silt_fraction = m.silt[i] / (a.sand[i] + m.silt[i] + m.clay[i] + a.organic_matter[i])
		clay_fraction = m.clay[i] / (a.sand[i] + m.silt[i] + m.clay[i] + a.organic_matter[i])
		fraction_minerals = sand_fraction + silt_fraction + clay_fraction
		organic_matter_fraction = a.organic_matter[i] / (a.sand[i] + m.silt[i] + m.clay[i] + a.organic_matter[i])
		s.heat_capacity[i] = m.bulk_density[i] * 0.73 * fraction_minerals + m.bulk_density[i] * 1.9 * organic_matter_fraction + 4.18 * ex.volumetric_water_content[i]
	}
}