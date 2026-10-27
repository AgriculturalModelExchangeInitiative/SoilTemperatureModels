from datetime import datetime
from math import *
from Simplace_Soil_Temperature.snowcovercalculator import model_snowcovercalculator, init_snowcovercalculator
from Simplace_Soil_Temperature.stmpsimcalculator import model_stmpsimcalculator, init_stmpsimcalculator
def model_soiltemperature(float cCarbonContent,
      float cAlbedo,
      int cInitialAgeOfSnow,
      float cInitialSnowWaterContent,
      float cSnowIsolationFactorA,
      float cSnowIsolationFactorB,
      float iAirTemperatureMax,
      float iAirTemperatureMin,
      float iGlobalSolarRadiation,
      float iRAIN,
      float iCropResidues,
      float iPotentialSoilEvaporation,
      float iLeafAreaIndex,
      float SoilTempArray[],
      float cSoilLayerDepth[],
      float cFirstDayMeanTemp,
      float cAverageGroundTemperature,
      float cAverageBulkDensity,
      float cDampingDepth,
      float iSoilWaterContent,
      float pInternalAlbedo,
      float SnowWaterContent,
      float SoilSurfaceTemperature,
      int AgeOfSnow,
      float rSoilTempArrayRate[],
      float pSoilLayerDepth[]):
    cdef float Albedo
    cdef float iTempMax
    cdef float iTempMin
    cdef float iRadiation
    cdef float iSoilTempArray[]
    cdef float rSnowWaterContentRate
    cdef float rSoilSurfaceTemperatureRate
    cdef int rAgeOfSnowRate
    cdef float SnowIsolationIndex
    cdef float cAVT
    cdef float cABD
    cdef float iSoilSurfaceTemperature
    Albedo = cAlbedo 
    iTempMax = iAirTemperatureMax 
    iTempMin = iAirTemperatureMin 
    iRadiation = iGlobalSolarRadiation 
    iSoilTempArray = SoilTempArray 
    cAVT = cAverageGroundTemperature 
    cABD = cAverageBulkDensity 
    SnowWaterContent, SoilSurfaceTemperature, AgeOfSnow, rSnowWaterContentRate, rSoilSurfaceTemperatureRate, rAgeOfSnowRate, SnowIsolationIndex = model_snowcovercalculator(cCarbonContent,cInitialAgeOfSnow,cInitialSnowWaterContent,Albedo,pInternalAlbedo,cSnowIsolationFactorA,cSnowIsolationFactorB,iTempMax,iTempMin,iRadiation,iRAIN,iCropResidues,iPotentialSoilEvaporation,iLeafAreaIndex,iSoilTempArray,SnowWaterContent,SoilSurfaceTemperature,AgeOfSnow)
    iSoilSurfaceTemperature = SoilSurfaceTemperature
    SoilTempArray, rSoilTempArrayRate = model_stmpsimcalculator(cSoilLayerDepth,cFirstDayMeanTemp,cAVT,cABD,cDampingDepth,iSoilWaterContent,iSoilSurfaceTemperature,SoilTempArray,rSoilTempArrayRate,pSoilLayerDepth)

    return (SoilSurfaceTemperature, SnowIsolationIndex, SnowWaterContent, rSnowWaterContentRate, rSoilSurfaceTemperatureRate, rAgeOfSnowRate, AgeOfSnow, SoilTempArray, rSoilTempArrayRate)

def init_soiltemperature(float cCarbonContent,
                           int cInitialAgeOfSnow,
                           float cInitialSnowWaterContent,
                           float Albedo,
                           float cSnowIsolationFactorA,
                           float cSnowIsolationFactorB,
                           float iTempMax,
                           float iTempMin,
                           float iRadiation,
                           float iRAIN,
                           float iCropResidues,
                           float iPotentialSoilEvaporation,
                           float iLeafAreaIndex,
                           float cSoilLayerDepth[],
                           float cFirstDayMeanTemp,
                           float cAVT,
                           float cABD,
                           float cDampingDepth,
                           float iSoilWaterContent):

    cdef float SoilTempArray[]
    cdef float pInternalAlbedo
    cdef float SnowWaterContent
    cdef float SoilSurfaceTemperature
    cdef int AgeOfSnow
    cdef float rSoilTempArrayRate[]
    cdef float pSoilLayerDepth[]
    pInternalAlbedo, SnowWaterContent, SoilSurfaceTemperature, AgeOfSnow = init_snowcovercalculator(cCarbonContent, cInitialAgeOfSnow, cInitialSnowWaterContent, Albedo, cSnowIsolationFactorA, cSnowIsolationFactorB, iTempMax, iTempMin, iRadiation, iRAIN, iCropResidues, iPotentialSoilEvaporation, iLeafAreaIndex)
    SoilTempArray, rSoilTempArrayRate, pSoilLayerDepth = init_stmpsimcalculator(cSoilLayerDepth, cFirstDayMeanTemp, cAVT, cABD, cDampingDepth, iSoilWaterContent)
    return (pInternalAlbedo, SnowWaterContent, SoilSurfaceTemperature, AgeOfSnow, SoilTempArray, rSoilTempArrayRate, pSoilLayerDepth)
