from datetime import datetime
from math import *
from BiomaSurfacePartonSoilSWATHourlyPartonC.surfacetemperatureparton import model_surfacetemperatureparton
from BiomaSurfacePartonSoilSWATHourlyPartonC.soiltemperatureswat import model_soiltemperatureswat, init_soiltemperatureswat
from BiomaSurfacePartonSoilSWATHourlyPartonC.volumetricheatcapacitykluitenberg import model_volumetricheatcapacitykluitenberg
from BiomaSurfacePartonSoilSWATHourlyPartonC.thermalconductivitysimulat import model_thermalconductivitysimulat, init_thermalconductivitysimulat
from BiomaSurfacePartonSoilSWATHourlyPartonC.thermaldiffu import model_thermaldiffu
from BiomaSurfacePartonSoilSWATHourlyPartonC.rangeofsoiltemperaturesdaycent import model_rangeofsoiltemperaturesdaycent, init_rangeofsoiltemperaturesdaycent
from BiomaSurfacePartonSoilSWATHourlyPartonC.hourlysoiltemperaturespartonlogan import model_hourlysoiltemperaturespartonlogan
def model_surfacepartonsoilswathourlypartonc(float AboveGroundBiomass,
      float AirTemperatureMinimum,
      float DayLength,
      float GlobalSolarRadiation,
      float AirTemperatureMaximum,
      float VolumetricWaterContent[],
      float SoilProfileDepth,
      float LagCoefficient,
      float AirTemperatureAnnualAverage,
      float LayerThickness[],
      float BulkDensity[],
      float Sand[],
      float Silt[],
      float Clay[],
      float OrganicMatter[],
      int layersNumber,
      float HourOfSunset,
      float HourOfSunrise):
    cdef float SurfaceSoilTemperature
    cdef float SurfaceTemperatureMinimum
    cdef float SurfaceTemperatureMaximum
    cdef float SoilTemperatureByLayers[]
    cdef float HeatCapacity[]
    cdef float ThermalConductivity[]
    cdef float ThermalDiffusivity[]
    cdef float SoilTemperatureRangeByLayers[]
    cdef float SoilTemperatureMinimum[]
    cdef float SoilTemperatureMaximum[]
    cdef float SoilTemperatureByLayersHourly[]
    SurfaceSoilTemperature, SurfaceTemperatureMinimum, SurfaceTemperatureMaximum = model_surfacetemperatureparton(GlobalSolarRadiation,DayLength,AboveGroundBiomass,AirTemperatureMinimum,AirTemperatureMaximum)
    SoilTemperatureByLayers = model_soiltemperatureswat(VolumetricWaterContent,SurfaceSoilTemperature,LayerThickness,LagCoefficient,SoilTemperatureByLayers,AirTemperatureAnnualAverage,BulkDensity,SoilProfileDepth)
    HeatCapacity = model_volumetricheatcapacitykluitenberg(VolumetricWaterContent,Sand,BulkDensity,OrganicMatter,HeatCapacity,Clay,Silt)
    ThermalConductivity = model_thermalconductivitysimulat(VolumetricWaterContent,BulkDensity,Clay,ThermalConductivity)
    ThermalDiffusivity = model_thermaldiffu(ThermalDiffusivity,ThermalConductivity,HeatCapacity,layersNumber)
    SoilTemperatureRangeByLayers, SoilTemperatureMinimum, SoilTemperatureMaximum = model_rangeofsoiltemperaturesdaycent(LayerThickness,SurfaceTemperatureMinimum,ThermalDiffusivity,SoilTemperatureByLayers,SurfaceTemperatureMaximum,SoilTemperatureRangeByLayers,SoilTemperatureMinimum,SoilTemperatureMaximum)
    SoilTemperatureByLayersHourly = model_hourlysoiltemperaturespartonlogan(SoilTemperatureByLayersHourly,HourOfSunrise,HourOfSunset,DayLength,SoilTemperatureMinimum,SoilTemperatureMaximum)

    return (SurfaceSoilTemperature, SurfaceTemperatureMinimum, SurfaceTemperatureMaximum, SoilTemperatureByLayers, HeatCapacity, ThermalConductivity, ThermalDiffusivity, SoilTemperatureRangeByLayers, SoilTemperatureMinimum, SoilTemperatureMaximum, SoilTemperatureByLayersHourly)

def init_surfacepartonsoilswathourlypartonc(float GlobalSolarRadiation,
                                              float DayLength,
                                              float AirTemperatureMinimum,
                                              float AirTemperatureMaximum,
                                              float VolumetricWaterContent[],
                                              float LayerThickness[],
                                              float LagCoefficient,
                                              float AirTemperatureAnnualAverage,
                                              float BulkDensity[],
                                              float SoilProfileDepth,
                                              float Clay[],
                                              float Silt[],
                                              int layersNumber,
                                              float HourOfSunrise,
                                              float HourOfSunset):

    cdef float SoilTemperatureByLayers[]
    cdef float HeatCapacity[]
    cdef float ThermalConductivity[]
    cdef float ThermalDiffusivity[]
    cdef float SoilTemperatureRangeByLayers[]
    cdef float SoilTemperatureMinimum[]
    cdef float SoilTemperatureMaximum[]
    cdef float SoilTemperatureByLayersHourly[]
    SoilTemperatureByLayers = init_soiltemperatureswat(VolumetricWaterContent, LayerThickness, LagCoefficient, AirTemperatureAnnualAverage, BulkDensity, SoilProfileDepth)
    ThermalConductivity = init_thermalconductivitysimulat(VolumetricWaterContent, BulkDensity, Clay)
    SoilTemperatureRangeByLayers, SoilTemperatureMinimum, SoilTemperatureMaximum = init_rangeofsoiltemperaturesdaycent(LayerThickness)
    return (SoilTemperatureByLayers, HeatCapacity, ThermalConductivity, ThermalDiffusivity, SoilTemperatureRangeByLayers, SoilTemperatureMinimum, SoilTemperatureMaximum, SoilTemperatureByLayersHourly)
