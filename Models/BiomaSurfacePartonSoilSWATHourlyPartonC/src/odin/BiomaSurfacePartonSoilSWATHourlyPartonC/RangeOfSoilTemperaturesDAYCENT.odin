package biomasurfacepartonsoilswathourlypartonc

import "core:math"
import "core:slice"

// - Name: RangeOfSoilTemperaturesDAYCENT -Version: 001, -Time step: 1
// - Description:
//             * Title: RangeOfSoilTemperaturesDAYCENT model
//             * Authors: simone.bregaglio
//             * Reference: http://bioma.jrc.ec.europa.eu/ontology/JRC_MARS_biophysical_domain.owl
//             * Institution: University Of Milan
//             * ExtendedDescription: Strategy for the calculation of soil thermal conductivity.Reference: DAYCENT model written in C code
//             * ShortDescription: Strategy for the calculation of soil thermal conductivity
Range_Of_Soil_Temperatures_Daycent :: struct {
	layer_thickness: [dynamic]f64, // Soil layer thickness [m]
}

make_range_of_soil_temperatures_daycent :: proc(allocator := context.allocator) -> (m: Range_Of_Soil_Temperatures_Daycent) {
	context.allocator = allocator
	return
}

destroy_range_of_soil_temperatures_daycent :: proc(m: ^Range_Of_Soil_Temperatures_Daycent) {
	delete(m.layer_thickness)
}

range_of_soil_temperatures_daycent_init :: proc(m: ^Range_Of_Soil_Temperatures_Daycent, s: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_State, s1: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_State, r: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_Rate, a: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_Auxiliary, ex: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_Exogenous, allocator := context.allocator) {
	context.allocator = allocator
	clear(&s.soil_temperature_range_by_layers)
	clear(&s.soil_temperature_minimum)
	clear(&s.soil_temperature_maximum)
	resize(&s.soil_temperature_range_by_layers, len(m.layer_thickness))
	slice.fill(s.soil_temperature_range_by_layers[:], 0.0)
	resize(&s.soil_temperature_maximum, len(m.layer_thickness))
	slice.fill(s.soil_temperature_maximum[:], 0.0)
	resize(&s.soil_temperature_minimum, len(m.layer_thickness))
	slice.fill(s.soil_temperature_minimum[:], 0.0)
}

// - inputs:
//             * name: LayerThickness
//                           ** description : Soil layer thickness
//                           ** inputtype : parameter
//                           ** parametercategory : constant
//                           ** datatype : DOUBLEARRAY
//                           ** len :
//                           ** max : 3
//                           ** min : 0.005
//                           ** default : 0.05
//                           ** unit : m
//             * name: SurfaceTemperatureMinimum
//                           ** description : Minimum surface soil temperature
//                           ** inputtype : variable
//                           ** variablecategory : auxiliary
//                           ** datatype : DOUBLE
//                           ** max : 60
//                           ** min : -60
//                           ** default : 10
//                           ** unit : degC
//             * name: ThermalDiffusivity
//                           ** description : Thermal diffusivity of soil layer
//                           ** inputtype : variable
//                           ** variablecategory : auxiliary
//                           ** datatype : DOUBLEARRAY
//                           ** len :
//                           ** max : 1
//                           ** min : 0
//                           ** default : 0.0025
//                           ** unit : mm s-1
//             * name: SoilTemperatureByLayers
//                           ** description : Soil temperature of each layer
//                           ** inputtype : variable
//                           ** variablecategory : auxiliary
//                           ** datatype : DOUBLEARRAY
//                           ** len :
//                           ** max : 60
//                           ** min : -60
//                           ** default : 15
//                           ** unit : degC
//             * name: SurfaceTemperatureMaximum
//                           ** description : Maximum surface soil temperature
//                           ** inputtype : variable
//                           ** variablecategory : auxiliary
//                           ** datatype : DOUBLE
//                           ** max : 60
//                           ** min : -60
//                           ** default : 25
//                           ** unit : degC
//             * name: SoilTemperatureRangeByLayers
//                           ** description : Soil temperature range by layers
//                           ** inputtype : variable
//                           ** variablecategory : state
//                           ** datatype : DOUBLEARRAY
//                           ** len :
//                           ** max : 50
//                           ** min : 0
//                           ** default :
//                           ** unit : degC
//             * name: SoilTemperatureMinimum
//                           ** description : Minimum soil temperature by layers
//                           ** inputtype : variable
//                           ** variablecategory : state
//                           ** datatype : DOUBLEARRAY
//                           ** len :
//                           ** max : 60
//                           ** min : -60
//                           ** default :
//                           ** unit : degC
//             * name: SoilTemperatureMaximum
//                           ** description : Maximum soil temperature by layers
//                           ** inputtype : variable
//                           ** variablecategory : state
//                           ** datatype : DOUBLEARRAY
//                           ** len :
//                           ** max : 60
//                           ** min : -60
//                           ** default :
//                           ** unit : degC
// - outputs:
//             * name: SoilTemperatureRangeByLayers
//                           ** description : Soil temperature range by layers
//                           ** datatype : DOUBLEARRAY
//                           ** variablecategory : state
//                           ** len :
//                           ** max : 50
//                           ** min : 0
//                           ** unit : degC
//             * name: SoilTemperatureMinimum
//                           ** description : Minimum soil temperature by layers
//                           ** datatype : DOUBLEARRAY
//                           ** variablecategory : state
//                           ** len :
//                           ** max : 60
//                           ** min : -60
//                           ** unit : degC
//             * name: SoilTemperatureMaximum
//                           ** description : Maximum soil temperature by layers
//                           ** datatype : DOUBLEARRAY
//                           ** variablecategory : state
//                           ** len :
//                           ** max : 60
//                           ** min : -60
//                           ** unit : degC
range_of_soil_temperatures_daycent_calculate_model :: proc(m: ^Range_Of_Soil_Temperatures_Daycent, s: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_State, s1: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_State, r: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_Rate, a: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_Auxiliary, ex: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_Exogenous, allocator := context.allocator) {
	context.allocator = allocator
	i: int
	_depth_bottom: f64
	_depth_center_layer: f64
	surface_diurnal_range: f64
	_depth_bottom = f64(0)
	_depth_center_layer = f64(0)
	surface_diurnal_range = a.surface_temperature_maximum - a.surface_temperature_minimum
	for i = 0; i < len(s.soil_temperature_by_layers); i += 1 {
		if i == 0 {
			_depth_center_layer = m.layer_thickness[0] * 100 / 2
			s.soil_temperature_range_by_layers[0] = surface_diurnal_range * math.exp(-_depth_center_layer * math.pow(0.00005 / s.thermal_diffusivity[0], f64(0.5)))
			s.soil_temperature_maximum[0] = s.soil_temperature_by_layers[0] + s.soil_temperature_range_by_layers[0] / 2
			s.soil_temperature_minimum[0] = s.soil_temperature_by_layers[0] - s.soil_temperature_range_by_layers[0] / 2
		} else {
			_depth_bottom = _depth_bottom + m.layer_thickness[i - 1] * 100
			_depth_center_layer = _depth_bottom + m.layer_thickness[i] * 100 / 2
			s.soil_temperature_range_by_layers[i] = surface_diurnal_range * math.exp(-_depth_center_layer * math.pow(0.00005 / s.thermal_diffusivity[i], f64(0.5)))
			s.soil_temperature_maximum[i] = s.soil_temperature_by_layers[i] + s.soil_temperature_range_by_layers[i] / 2
			s.soil_temperature_minimum[i] = s.soil_temperature_by_layers[i] - s.soil_temperature_range_by_layers[i] / 2
		}
	}
}