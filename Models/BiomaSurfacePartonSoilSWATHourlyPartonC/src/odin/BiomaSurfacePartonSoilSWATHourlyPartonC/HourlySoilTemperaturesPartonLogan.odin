package biomasurfacepartonsoilswathourlypartonc

import "core:math"

// - Name: HourlySoilTemperaturesPartonLogan -Version: 001, -Time step: 1
// - Description:
//             * Title: HourlySoilTemperaturesPartonLogan model
//             * Authors: simone.bregaglio
//             * Reference: http://bioma.jrc.ec.europa.eu/ontology/JRC_MARS_biophysical_domain.owl
//             * Institution: University Of Milan
//             * ExtendedDescription: Strategy for the calculation of hourly soil temperature. Reference: Parton, W.J.  and  Logan, J.A.,  1981. A model for diurnal variation  in soil  and  air temperature. Agric. Meteorol., 23: 205-216.
//             * ShortDescription: Strategy for the calculation of hourly soil temperature
Hourly_Soil_Temperatures_Parton_Logan :: struct {
}

make_hourly_soil_temperatures_parton_logan :: proc(allocator := context.allocator) -> (m: Hourly_Soil_Temperatures_Parton_Logan) {
	context.allocator = allocator
	return
}

destroy_hourly_soil_temperatures_parton_logan :: proc(m: ^Hourly_Soil_Temperatures_Parton_Logan) {
}

// - inputs:
//             * name: SoilTemperatureByLayersHourly
//                           ** description : Hourly soil temperature by layers
//                           ** inputtype : variable
//                           ** variablecategory : state
//                           ** datatype : DOUBLEARRAY
//                           ** len :
//                           ** max : 50
//                           ** min : -50
//                           ** default : 15
//                           ** unit : degC
//             * name: HourOfSunrise
//                           ** description : Hour of sunrise
//                           ** inputtype : variable
//                           ** variablecategory : exogenous
//                           ** datatype : DOUBLE
//                           ** max : 24
//                           ** min : 0
//                           ** default : 6
//                           ** unit : h
//             * name: HourOfSunset
//                           ** description : Hour of sunset
//                           ** inputtype : variable
//                           ** variablecategory : exogenous
//                           ** datatype : DOUBLE
//                           ** max : 24
//                           ** min : 0
//                           ** default : 17
//                           ** unit : h
//             * name: DayLength
//                           ** description : Length of the day
//                           ** inputtype : variable
//                           ** variablecategory : exogenous
//                           ** datatype : DOUBLE
//                           ** max : 24
//                           ** min : 0
//                           ** default : 10
//                           ** unit : h
//             * name: SoilTemperatureMinimum
//                           ** description : Minimum soil temperature by layers
//                           ** inputtype : variable
//                           ** variablecategory : auxiliary
//                           ** datatype : DOUBLEARRAY
//                           ** len :
//                           ** max : 60
//                           ** min : -60
//                           ** default : 15
//                           ** unit : degC
//             * name: SoilTemperatureMaximum
//                           ** description : Maximum soil temperature by layers
//                           ** inputtype : variable
//                           ** variablecategory : auxiliary
//                           ** datatype : DOUBLEARRAY
//                           ** len :
//                           ** max : 60
//                           ** min : -60
//                           ** default : 15
//                           ** unit : degC
// - outputs:
//             * name: SoilTemperatureByLayersHourly
//                           ** description : Hourly soil temperature by layers
//                           ** datatype : DOUBLEARRAY
//                           ** variablecategory : state
//                           ** len :
//                           ** max : 50
//                           ** min : -50
//                           ** unit : degC
hourly_soil_temperatures_parton_logan_calculate_model :: proc(m: ^Hourly_Soil_Temperatures_Parton_Logan, s: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_State, s1: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_State, r: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_Rate, a: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_Auxiliary, ex: ^Surface_Parton_Soil_Swat_Hourly_Parton_C_Exogenous, allocator := context.allocator) {
	context.allocator = allocator
	h: int
	i: int
	temperature_at_sunset: f64
	for i = 0; i < len(s.soil_temperature_minimum); i += 1 {
		for h = 0; h < 24; h += 1 {
			if h >= int(ex.hour_of_sunrise) && h <= int(ex.hour_of_sunset) {
				s.soil_temperature_by_layers_hourly[i * 24 + h] = s.soil_temperature_minimum[i] + (s.soil_temperature_maximum[i] - s.soil_temperature_minimum[i]) * math.sin(math.PI * (f64(h - 12) + ex.day_length / 2) / (ex.day_length + 2 * 1.8))
			}
		}
		temperature_at_sunset = s.soil_temperature_by_layers_hourly[i + int(ex.hour_of_sunset)]
		for h = 0; h < 24; h += 1 {
			if h > int(ex.hour_of_sunset) {
				s.soil_temperature_by_layers_hourly[i + h] = (s.soil_temperature_minimum[i] - temperature_at_sunset * math.exp(-(24 - ex.day_length) / 2.2) + (temperature_at_sunset - s.soil_temperature_minimum[i]) * math.exp(-(f64(h) - ex.hour_of_sunset) / 2.2)) / (1 - math.exp(-(24 - ex.day_length) / 2.2))
			} else if h <= int(ex.hour_of_sunrise) {
				s.soil_temperature_by_layers_hourly[i + h] = (s.soil_temperature_minimum[i] - temperature_at_sunset * math.exp(-(24 - ex.day_length) / 2.2) + (temperature_at_sunset - s.soil_temperature_minimum[i]) * math.exp(-(f64(h + 24) - ex.hour_of_sunset) / 2.2)) / (1 - math.exp(-(24 - ex.day_length) / 2.2))
			}
		}
	}
}