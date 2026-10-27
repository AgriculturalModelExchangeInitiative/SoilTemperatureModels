from datetime import datetime
from math import *
from BiomaSurfaceSWATSoilSWATC.surfacetemperatureswat import model_surfacetemperatureswat
from BiomaSurfaceSWATSoilSWATC.soiltemperatureswat import model_soiltemperatureswat, init_soiltemperatureswat
def model_surfaceswatsoilswatc(float AirTemperatureMaximum,
      float AirTemperatureMinimum,
      float GlobalSolarRadiation,
      float AboveGroundBiomass,
      float WaterEquivalentOfSnowPack,
      float Albedo,
      float BulkDensity[],
      float AirTemperatureAnnualAverage,
      float VolumetricWaterContent[],
      float SoilProfileDepth,
      float LagCoefficient,
      float LayerThickness[]):
    cdef float SoilTemperatureByLayers[]
    cdef float SurfaceSoilTemperature
    SurfaceSoilTemperature = model_surfacetemperatureswat(GlobalSolarRadiation,SoilTemperatureByLayers,AirTemperatureMaximum,AirTemperatureMinimum,Albedo,AboveGroundBiomass,WaterEquivalentOfSnowPack)
    SoilTemperatureByLayers = model_soiltemperatureswat(VolumetricWaterContent,SurfaceSoilTemperature,LayerThickness,LagCoefficient,SoilTemperatureByLayers,AirTemperatureAnnualAverage,BulkDensity,SoilProfileDepth)

    return (SurfaceSoilTemperature, SoilTemperatureByLayers)

def init_surfaceswatsoilswatc(float GlobalSolarRadiation,
                                float AirTemperatureMaximum,
                                float AirTemperatureMinimum,
                                float Albedo,
                                float WaterEquivalentOfSnowPack,
                                float VolumetricWaterContent[],
                                float LayerThickness[],
                                float LagCoefficient,
                                float AirTemperatureAnnualAverage,
                                float BulkDensity[],
                                float SoilProfileDepth):

    cdef float SoilTemperatureByLayers[]
    SoilTemperatureByLayers = init_soiltemperatureswat(VolumetricWaterContent, LayerThickness, LagCoefficient, AirTemperatureAnnualAverage, BulkDensity, SoilProfileDepth)
    return (SoilTemperatureByLayers)
