#define _USE_MATH_DEFINES
#include <cmath>
#include <iostream>
#include <vector>
#include <string>
#include <numeric>
#include <algorithm>
#include <array>
#include <map>
#include <set>
#include <tuple>
#include "SoilLayerTemperature.h"
using namespace Monica_SoilTemp;
void SoilLayerTemperature::Init(SoilTemperatureState &s, SoilTemperatureState &s1, SoilTemperatureRate &r, SoilTemperatureAuxiliary &a, SoilTemperatureExogenous &ex)
{
    double soilSurfaceTemperature = 0.0;
    std::vector<double> soilTemperature(noOfTempLayers);
    std::vector<double> V(noOfTempLayers);
    std::vector<double> B(noOfTempLayers);
    std::vector<double> volumeMatrix(noOfTempLayers);
    std::vector<double> volumeMatrixOld(noOfTempLayers);
    std::vector<double> matrixPrimaryDiagonal(noOfTempLayers);
    std::vector<double> matrixSecondaryDiagonal(noOfTempLayersPlus1);
    std::vector<double> heatConductivity(noOfTempLayers);
    std::vector<double> heatConductivityMean(noOfTempLayers);
    std::vector<double> heatCapacity(noOfTempLayers);
    soilTemperature = std::move(std::vector<double>(noOfTempLayers, 0.0));
    V = std::move(std::vector<double>(noOfTempLayers, 0.0));
    B = std::move(std::vector<double>(noOfTempLayers, 0.0));
    volumeMatrix = std::move(std::vector<double>(noOfTempLayers, 0.0));
    volumeMatrixOld = std::move(std::vector<double>(noOfTempLayers, 0.0));
    matrixPrimaryDiagonal = std::move(std::vector<double>(noOfTempLayers, 0.0));
    matrixSecondaryDiagonal = std::move(std::vector<double>(noOfTempLayersPlus1, 0.0));
    heatConductivity = std::move(std::vector<double>(noOfTempLayers, 0.0));
    heatConductivityMean = std::move(std::vector<double>(noOfTempLayers, 0.0));
    heatCapacity = std::move(std::vector<double>(noOfTempLayers, 0.0));
    int groundLayer;
    int bottomLayer;
    double lti_1;
    double lti;
    double ts;
    double dw;
    double cw;
    double dq;
    double cq;
    double da;
    double ca;
    double dh;
    double ch;
    double sbdi;
    double smi;
    double sati;
    double somi;
    double hci_1;
    double hci;
    std::vector<double> lt(noOfTempLayers);
    int i;
    for (i=0 ; i!=noOfSoilLayers ; i+=1)
    {
        soilTemperature[i] = (1.0 - (float(i) / noOfSoilLayers)) * initialSurfaceTemp + (float(i) / noOfSoilLayers * baseTemp);
    }
    groundLayer = noOfTempLayers - 2;
    bottomLayer = noOfTempLayers - 1;
    for (i=0 ; i!=noOfTempLayers ; i+=1)
    {
        lt[i] = layerThickness[i];
    }
    lt[groundLayer] = 2.0 * lt[(groundLayer - 1)];
    lt[bottomLayer] = 1.0;
    soilTemperature[groundLayer] = (soilTemperature[groundLayer - 1] + baseTemp) * 0.5;
    soilTemperature[bottomLayer] = baseTemp;
    V[0] = lt[0];
    B[0] = 2.0 / lt[0];
    for (i=1 ; i!=noOfTempLayers ; i+=1)
    {
        lti_1 = lt[i - 1];
        lti = lt[i];
        B[i] = 2.0 / (lti + lti_1);
        V[i] = lti * nTau;
    }
    ts = timeStep;
    dw = densityWater;
    cw = specificHeatCapacityWater;
    dq = quartzRawDensity;
    cq = specificHeatCapacityQuartz;
    da = densityAir;
    ca = specificHeatCapacityAir;
    dh = densityHumus;
    ch = specificHeatCapacityHumus;
    for (i=0 ; i!=noOfSoilLayers ; i+=1)
    {
        sbdi = soilBulkDensity[i];
        smi = soilMoistureConst[i];
        heatConductivity[i] = (3.0 * (sbdi / 1000.0) - 1.7) * 0.001 / (1.0 + ((11.5 - (5.0 * (sbdi / 1000.0))) * std::exp(-50.0 * std::pow(smi / (sbdi / 1000.0), 1.5)))) * 86400.0 * ts * 100.0 * 4.184;
        sati = saturation[i];
        somi = soilOrganicMatter[i] / da * sbdi;
        heatCapacity[i] = smi * dw * cw + ((sati - smi) * da * ca) + (somi * dh * ch) + ((1.0 - sati - somi) * dq * cq);
    }
    heatCapacity[groundLayer] = heatCapacity[groundLayer - 1];
    heatCapacity[bottomLayer] = heatCapacity[groundLayer];
    heatConductivity[groundLayer] = heatConductivity[groundLayer - 1];
    heatConductivity[bottomLayer] = heatConductivity[groundLayer];
    soilSurfaceTemperature = initialSurfaceTemp;
    heatConductivityMean[0] = heatConductivity[0];
    for (i=1 ; i!=noOfTempLayers ; i+=1)
    {
        lti_1 = lt[i - 1];
        lti = lt[i];
        hci_1 = heatConductivity[i - 1];
        hci = heatConductivity[i];
        heatConductivityMean[i] = (lti_1 * hci_1 + (lti * hci)) / (lti + lti_1);
    }
    for (i=0 ; i!=noOfTempLayers ; i+=1)
    {
        volumeMatrix[i] = V[i] * heatCapacity[i];
        volumeMatrixOld[i] = volumeMatrix[i];
        matrixSecondaryDiagonal[i] = -B[i] * heatConductivityMean[i];
    }
    matrixSecondaryDiagonal[bottomLayer + 1] = 0.0;
    for (i=0 ; i!=noOfTempLayers ; i+=1)
    {
        matrixPrimaryDiagonal[i] = volumeMatrix[i] - matrixSecondaryDiagonal[i] - matrixSecondaryDiagonal[i + 1];
    }
    s.setsoilSurfaceTemperature(soilSurfaceTemperature);
    s.setsoilTemperature(soilTemperature);
    s.setV(V);
    s.setB(B);
    s.setvolumeMatrix(volumeMatrix);
    s.setvolumeMatrixOld(volumeMatrixOld);
    s.setmatrixPrimaryDiagonal(matrixPrimaryDiagonal);
    s.setmatrixSecondaryDiagonal(matrixSecondaryDiagonal);
    s.setheatConductivity(heatConductivity);
    s.setheatConductivityMean(heatConductivityMean);
    s.setheatCapacity(heatCapacity);
}
SoilLayerTemperature::SoilLayerTemperature() {}
int SoilLayerTemperature::getnoOfSoilLayers() { return this->noOfSoilLayers; }
int SoilLayerTemperature::getnoOfTempLayers() { return this->noOfTempLayers; }
int SoilLayerTemperature::getnoOfTempLayersPlus1() { return this->noOfTempLayersPlus1; }
double SoilLayerTemperature::gettimeStep() { return this->timeStep; }
std::vector<double> & SoilLayerTemperature::getsoilMoistureConst() { return this->soilMoistureConst; }
double SoilLayerTemperature::getbaseTemp() { return this->baseTemp; }
double SoilLayerTemperature::getinitialSurfaceTemp() { return this->initialSurfaceTemp; }
double SoilLayerTemperature::getdensityAir() { return this->densityAir; }
double SoilLayerTemperature::getspecificHeatCapacityAir() { return this->specificHeatCapacityAir; }
double SoilLayerTemperature::getdensityHumus() { return this->densityHumus; }
double SoilLayerTemperature::getspecificHeatCapacityHumus() { return this->specificHeatCapacityHumus; }
double SoilLayerTemperature::getdensityWater() { return this->densityWater; }
double SoilLayerTemperature::getspecificHeatCapacityWater() { return this->specificHeatCapacityWater; }
double SoilLayerTemperature::getquartzRawDensity() { return this->quartzRawDensity; }
double SoilLayerTemperature::getspecificHeatCapacityQuartz() { return this->specificHeatCapacityQuartz; }
double SoilLayerTemperature::getnTau() { return this->nTau; }
std::vector<double> & SoilLayerTemperature::getlayerThickness() { return this->layerThickness; }
std::vector<double> & SoilLayerTemperature::getsoilBulkDensity() { return this->soilBulkDensity; }
std::vector<double> & SoilLayerTemperature::getsaturation() { return this->saturation; }
std::vector<double> & SoilLayerTemperature::getsoilOrganicMatter() { return this->soilOrganicMatter; }
void SoilLayerTemperature::setnoOfSoilLayers(int _noOfSoilLayers) { this->noOfSoilLayers = _noOfSoilLayers; }
void SoilLayerTemperature::setnoOfTempLayers(int _noOfTempLayers) { this->noOfTempLayers = _noOfTempLayers; }
void SoilLayerTemperature::setnoOfTempLayersPlus1(int _noOfTempLayersPlus1) { this->noOfTempLayersPlus1 = _noOfTempLayersPlus1; }
void SoilLayerTemperature::settimeStep(double _timeStep) { this->timeStep = _timeStep; }
void SoilLayerTemperature::setsoilMoistureConst(std::vector<double> const &_soilMoistureConst){
    this->soilMoistureConst = _soilMoistureConst;
}
void SoilLayerTemperature::setbaseTemp(double _baseTemp) { this->baseTemp = _baseTemp; }
void SoilLayerTemperature::setinitialSurfaceTemp(double _initialSurfaceTemp) { this->initialSurfaceTemp = _initialSurfaceTemp; }
void SoilLayerTemperature::setdensityAir(double _densityAir) { this->densityAir = _densityAir; }
void SoilLayerTemperature::setspecificHeatCapacityAir(double _specificHeatCapacityAir) { this->specificHeatCapacityAir = _specificHeatCapacityAir; }
void SoilLayerTemperature::setdensityHumus(double _densityHumus) { this->densityHumus = _densityHumus; }
void SoilLayerTemperature::setspecificHeatCapacityHumus(double _specificHeatCapacityHumus) { this->specificHeatCapacityHumus = _specificHeatCapacityHumus; }
void SoilLayerTemperature::setdensityWater(double _densityWater) { this->densityWater = _densityWater; }
void SoilLayerTemperature::setspecificHeatCapacityWater(double _specificHeatCapacityWater) { this->specificHeatCapacityWater = _specificHeatCapacityWater; }
void SoilLayerTemperature::setquartzRawDensity(double _quartzRawDensity) { this->quartzRawDensity = _quartzRawDensity; }
void SoilLayerTemperature::setspecificHeatCapacityQuartz(double _specificHeatCapacityQuartz) { this->specificHeatCapacityQuartz = _specificHeatCapacityQuartz; }
void SoilLayerTemperature::setnTau(double _nTau) { this->nTau = _nTau; }
void SoilLayerTemperature::setlayerThickness(std::vector<double> const &_layerThickness){
    this->layerThickness = _layerThickness;
}
void SoilLayerTemperature::setsoilBulkDensity(std::vector<double> const &_soilBulkDensity){
    this->soilBulkDensity = _soilBulkDensity;
}
void SoilLayerTemperature::setsaturation(std::vector<double> const &_saturation){
    this->saturation = _saturation;
}
void SoilLayerTemperature::setsoilOrganicMatter(std::vector<double> const &_soilOrganicMatter){
    this->soilOrganicMatter = _soilOrganicMatter;
}
void SoilLayerTemperature::Calculate_Model(SoilTemperatureState &s, SoilTemperatureState &s1, SoilTemperatureRate &r, SoilTemperatureAuxiliary &a, SoilTemperatureExogenous &ex)
{
    //- Name: SoilLayerTemperature -Version: 1, -Time step: 1
    //- Description:
    //            * Title: Model of the soil layer temperatures
    //            * Authors: Michael Berg-Mohnicke
    //            * Reference: None
    //            * Institution: ZALF e.V.
    //            * ExtendedDescription: None
    //            * ShortDescription: Calculates the soil temperature at all soil layers
    //- inputs:
    //            * name: noOfSoilLayers
    //                          ** description : noOfSoilLayers
    //                          ** inputtype : parameter
    //                          ** parametercategory : constant
    //                          ** datatype : INT
    //                          ** max : 
    //                          ** min : 
    //                          ** default : 20
    //                          ** unit : dimensionless
    //            * name: noOfTempLayers
    //                          ** description : noOfTempLayers=noOfSoilLayers+2
    //                          ** inputtype : parameter
    //                          ** parametercategory : constant
    //                          ** datatype : INT
    //                          ** max : 
    //                          ** min : 
    //                          ** default : 22
    //                          ** unit : dimensionless
    //            * name: noOfTempLayersPlus1
    //                          ** description : for matrixSecondaryDiagonal
    //                          ** inputtype : parameter
    //                          ** parametercategory : constant
    //                          ** datatype : INT
    //                          ** max : 
    //                          ** min : 
    //                          ** default : 23
    //                          ** unit : dimensionless
    //            * name: soilSurfaceTemperature
    //                          ** description : current soilSurfaceTemperature
    //                          ** inputtype : variable
    //                          ** variablecategory : state
    //                          ** datatype : DOUBLE
    //                          ** max : 80.0
    //                          ** min : -50.0
    //                          ** default : 0.0
    //                          ** unit : °C
    //            * name: timeStep
    //                          ** description : timeStep
    //                          ** inputtype : parameter
    //                          ** parametercategory : constant
    //                          ** datatype : DOUBLE
    //                          ** max : 
    //                          ** min : 
    //                          ** default : 1.0
    //                          ** unit : dimensionless
    //            * name: soilMoistureConst
    //                          ** description : constant soilmoisture during the model run
    //                          ** inputtype : parameter
    //                          ** parametercategory : constant
    //                          ** datatype : DOUBLEARRAY
    //                          ** len : noOfSoilLayers
    //                          ** max : 
    //                          ** min : 
    //                          ** default : 
    //                          ** unit : m**3/m**3
    //            * name: baseTemp
    //                          ** description : baseTemperature
    //                          ** inputtype : parameter
    //                          ** parametercategory : constant
    //                          ** datatype : DOUBLE
    //                          ** max : 
    //                          ** min : 
    //                          ** default : 9.5
    //                          ** unit : °C
    //            * name: initialSurfaceTemp
    //                          ** description : initialSurfaceTemperature
    //                          ** inputtype : parameter
    //                          ** parametercategory : constant
    //                          ** datatype : DOUBLE
    //                          ** max : 
    //                          ** min : 
    //                          ** default : 10.0
    //                          ** unit : °C
    //            * name: densityAir
    //                          ** description : DensityAir
    //                          ** inputtype : parameter
    //                          ** parametercategory : constant
    //                          ** datatype : DOUBLE
    //                          ** max : 
    //                          ** min : 
    //                          ** default : 1.25
    //                          ** unit : kg/m**3
    //            * name: specificHeatCapacityAir
    //                          ** description : SpecificHeatCapacityAir
    //                          ** inputtype : parameter
    //                          ** parametercategory : constant
    //                          ** datatype : DOUBLE
    //                          ** max : 
    //                          ** min : 
    //                          ** default : 1005.0
    //                          ** unit : J/kg/K
    //            * name: densityHumus
    //                          ** description : DensityHumus
    //                          ** inputtype : parameter
    //                          ** parametercategory : constant
    //                          ** datatype : DOUBLE
    //                          ** max : 
    //                          ** min : 
    //                          ** default : 1300.0
    //                          ** unit : kg/m**3
    //            * name: specificHeatCapacityHumus
    //                          ** description : SpecificHeatCapacityHumus
    //                          ** inputtype : parameter
    //                          ** parametercategory : constant
    //                          ** datatype : DOUBLE
    //                          ** max : 
    //                          ** min : 
    //                          ** default : 1920.0
    //                          ** unit : J/kg/K
    //            * name: densityWater
    //                          ** description : DensityWater
    //                          ** inputtype : parameter
    //                          ** parametercategory : constant
    //                          ** datatype : DOUBLE
    //                          ** max : 
    //                          ** min : 
    //                          ** default : 1000.0
    //                          ** unit : kg/m**3
    //            * name: specificHeatCapacityWater
    //                          ** description : SpecificHeatCapacityWater
    //                          ** inputtype : parameter
    //                          ** parametercategory : constant
    //                          ** datatype : DOUBLE
    //                          ** max : 
    //                          ** min : 
    //                          ** default : 4192.0
    //                          ** unit : J/kg/K
    //            * name: quartzRawDensity
    //                          ** description : QuartzRawDensity
    //                          ** inputtype : parameter
    //                          ** parametercategory : constant
    //                          ** datatype : DOUBLE
    //                          ** max : 
    //                          ** min : 
    //                          ** default : 2650.0
    //                          ** unit : kg/m**3
    //            * name: specificHeatCapacityQuartz
    //                          ** description : SpecificHeatCapacityQuartz
    //                          ** inputtype : parameter
    //                          ** parametercategory : constant
    //                          ** datatype : DOUBLE
    //                          ** max : 
    //                          ** min : 
    //                          ** default : 750.0
    //                          ** unit : J/kg/K
    //            * name: nTau
    //                          ** description : NTau
    //                          ** inputtype : parameter
    //                          ** parametercategory : constant
    //                          ** datatype : DOUBLE
    //                          ** max : 
    //                          ** min : 
    //                          ** default : 0.65
    //                          ** unit : ?
    //            * name: layerThickness
    //                          ** description : layerThickness; the ground and bottom layer (the last two) get 2 * the last soil layer's and 1 m
    //                          ** inputtype : parameter
    //                          ** parametercategory : constant
    //                          ** datatype : DOUBLEARRAY
    //                          ** len : noOfTempLayers
    //                          ** max : 
    //                          ** min : 
    //                          ** default : 
    //                          ** unit : m
    //            * name: soilBulkDensity
    //                          ** description : bulkDensity
    //                          ** inputtype : parameter
    //                          ** parametercategory : constant
    //                          ** datatype : DOUBLEARRAY
    //                          ** len : noOfSoilLayers
    //                          ** max : 
    //                          ** min : 
    //                          ** default : 
    //                          ** unit : kg/m**3
    //            * name: saturation
    //                          ** description : saturation
    //                          ** inputtype : parameter
    //                          ** parametercategory : constant
    //                          ** datatype : DOUBLEARRAY
    //                          ** len : noOfSoilLayers
    //                          ** max : 
    //                          ** min : 
    //                          ** default : 
    //                          ** unit : m**3/m**3
    //            * name: soilOrganicMatter
    //                          ** description : soilOrganicMatter
    //                          ** inputtype : parameter
    //                          ** parametercategory : constant
    //                          ** datatype : DOUBLEARRAY
    //                          ** len : noOfSoilLayers
    //                          ** max : 
    //                          ** min : 
    //                          ** default : 
    //                          ** unit : m**3/m**3
    //            * name: soilTemperature
    //                          ** description : soilTemperature
    //                          ** inputtype : variable
    //                          ** variablecategory : state
    //                          ** datatype : DOUBLEARRAY
    //                          ** len : noOfTempLayers
    //                          ** max : 
    //                          ** min : 
    //                          ** default : 
    //                          ** unit : °C
    //            * name: V
    //                          ** description : V
    //                          ** inputtype : variable
    //                          ** variablecategory : state
    //                          ** datatype : DOUBLEARRAY
    //                          ** len : noOfTempLayers
    //                          ** max : 
    //                          ** min : 
    //                          ** default : 
    //                          ** unit : °C
    //            * name: B
    //                          ** description : B
    //                          ** inputtype : variable
    //                          ** variablecategory : state
    //                          ** datatype : DOUBLEARRAY
    //                          ** len : noOfTempLayers
    //                          ** max : 
    //                          ** min : 
    //                          ** default : 
    //                          ** unit : °C
    //            * name: volumeMatrix
    //                          ** description : volumeMatrix
    //                          ** inputtype : variable
    //                          ** variablecategory : state
    //                          ** datatype : DOUBLEARRAY
    //                          ** len : noOfTempLayers
    //                          ** max : 
    //                          ** min : 
    //                          ** default : 
    //                          ** unit : °C
    //            * name: volumeMatrixOld
    //                          ** description : volumeMatrixOld
    //                          ** inputtype : variable
    //                          ** variablecategory : state
    //                          ** datatype : DOUBLEARRAY
    //                          ** len : noOfTempLayers
    //                          ** max : 
    //                          ** min : 
    //                          ** default : 
    //                          ** unit : °C
    //            * name: matrixPrimaryDiagonal
    //                          ** description : matrixPrimaryDiagonal
    //                          ** inputtype : variable
    //                          ** variablecategory : state
    //                          ** datatype : DOUBLEARRAY
    //                          ** len : noOfTempLayers
    //                          ** max : 
    //                          ** min : 
    //                          ** default : 
    //                          ** unit : °C
    //            * name: matrixSecondaryDiagonal
    //                          ** description : matrixSecondaryDiagonal
    //                          ** inputtype : variable
    //                          ** variablecategory : state
    //                          ** datatype : DOUBLEARRAY
    //                          ** len : noOfTempLayersPlus1
    //                          ** max : 
    //                          ** min : 
    //                          ** default : 
    //                          ** unit : °C
    //            * name: heatConductivity
    //                          ** description : heatConductivity
    //                          ** inputtype : variable
    //                          ** variablecategory : state
    //                          ** datatype : DOUBLEARRAY
    //                          ** len : noOfTempLayers
    //                          ** max : 
    //                          ** min : 
    //                          ** default : 
    //                          ** unit : °C
    //            * name: heatConductivityMean
    //                          ** description : heatConductivityMean
    //                          ** inputtype : variable
    //                          ** variablecategory : state
    //                          ** datatype : DOUBLEARRAY
    //                          ** len : noOfTempLayers
    //                          ** max : 
    //                          ** min : 
    //                          ** default : 
    //                          ** unit : °C
    //            * name: heatCapacity
    //                          ** description : heatCapacity
    //                          ** inputtype : variable
    //                          ** variablecategory : state
    //                          ** datatype : DOUBLEARRAY
    //                          ** len : noOfTempLayers
    //                          ** max : 
    //                          ** min : 
    //                          ** default : 
    //                          ** unit : °C
    //- outputs:
    //            * name: soilTemperature
    //                          ** description : soilTemperature next day
    //                          ** variablecategory : state
    //                          ** datatype : DOUBLEARRAY
    //                          ** len : noOfTempLayers
    //                          ** max : 
    //                          ** min : 
    //                          ** unit : °C
    //            * name: V
    //                          ** description : V
    //                          ** variablecategory : state
    //                          ** datatype : DOUBLEARRAY
    //                          ** len : noOfTempLayers
    //                          ** max : 
    //                          ** min : 
    //                          ** unit : °C
    //            * name: B
    //                          ** description : B
    //                          ** variablecategory : state
    //                          ** datatype : DOUBLEARRAY
    //                          ** len : noOfTempLayers
    //                          ** max : 
    //                          ** min : 
    //                          ** unit : °C
    //            * name: volumeMatrix
    //                          ** description : volumeMatrix
    //                          ** variablecategory : state
    //                          ** datatype : DOUBLEARRAY
    //                          ** len : noOfTempLayers
    //                          ** max : 
    //                          ** min : 
    //                          ** unit : °C
    //            * name: volumeMatrixOld
    //                          ** description : volumeMatrixOld
    //                          ** variablecategory : state
    //                          ** datatype : DOUBLEARRAY
    //                          ** len : noOfTempLayers
    //                          ** max : 
    //                          ** min : 
    //                          ** unit : °C
    //            * name: matrixPrimaryDiagonal
    //                          ** description : matrixPrimaryDiagonal
    //                          ** variablecategory : state
    //                          ** datatype : DOUBLEARRAY
    //                          ** len : noOfTempLayers
    //                          ** max : 
    //                          ** min : 
    //                          ** unit : °C
    //            * name: matrixSecondaryDiagonal
    //                          ** description : matrixSecondaryDiagonal
    //                          ** variablecategory : state
    //                          ** datatype : DOUBLEARRAY
    //                          ** len : noOfTempLayersPlus1
    //                          ** max : 
    //                          ** min : 
    //                          ** unit : °C
    //            * name: heatConductivity
    //                          ** description : heatConductivity
    //                          ** variablecategory : state
    //                          ** datatype : DOUBLEARRAY
    //                          ** len : noOfTempLayers
    //                          ** max : 
    //                          ** min : 
    //                          ** unit : °C
    //            * name: heatConductivityMean
    //                          ** description : heatConductivityMean
    //                          ** variablecategory : state
    //                          ** datatype : DOUBLEARRAY
    //                          ** len : noOfTempLayers
    //                          ** max : 
    //                          ** min : 
    //                          ** unit : °C
    //            * name: heatCapacity
    //                          ** description : heatCapacity
    //                          ** variablecategory : state
    //                          ** datatype : DOUBLEARRAY
    //                          ** len : noOfTempLayers
    //                          ** max : 
    //                          ** min : 
    //                          ** unit : °C
    double soilSurfaceTemperature = s.getsoilSurfaceTemperature();
    std::vector<double> & soilTemperature = s.getsoilTemperature();
    std::vector<double> & V = s.getV();
    std::vector<double> & B = s.getB();
    std::vector<double> & volumeMatrix = s.getvolumeMatrix();
    std::vector<double> & volumeMatrixOld = s.getvolumeMatrixOld();
    std::vector<double> & matrixPrimaryDiagonal = s.getmatrixPrimaryDiagonal();
    std::vector<double> & matrixSecondaryDiagonal = s.getmatrixSecondaryDiagonal();
    std::vector<double> & heatConductivity = s.getheatConductivity();
    std::vector<double> & heatConductivityMean = s.getheatConductivityMean();
    std::vector<double> & heatCapacity = s.getheatCapacity();
    int groundLayer;
    int bottomLayer;
    int i;
    int j;
    int j_1;
    std::vector<double> solution(noOfTempLayers);
    std::vector<double> matrixDiagonal(noOfTempLayers);
    std::vector<double> matrixLowerTriangle(noOfTempLayers);
    std::vector<double> heatFlow(noOfTempLayers);
    groundLayer = noOfTempLayers - 2;
    bottomLayer = noOfTempLayers - 1;
    for (i=0 ; i!=noOfTempLayers ; i+=1)
    {
        heatFlow[i] = 0.0;
        matrixLowerTriangle[i] = 0.0;
    }
    heatFlow[0] = soilSurfaceTemperature * B[0] * heatConductivityMean[0];
    for (i=0 ; i!=noOfTempLayers ; i+=1)
    {
        solution[i] = (volumeMatrixOld[i] + ((volumeMatrix[i] - volumeMatrixOld[i]) / layerThickness[i])) * soilTemperature[i] + heatFlow[i];
    }
    matrixDiagonal[0] = matrixPrimaryDiagonal[0];
    for (i=1 ; i!=noOfTempLayers ; i+=1)
    {
        matrixLowerTriangle[i] = matrixSecondaryDiagonal[i] / matrixDiagonal[(i - 1)];
        matrixDiagonal[i] = matrixPrimaryDiagonal[i] - (matrixLowerTriangle[i] * matrixSecondaryDiagonal[i]);
    }
    for (i=1 ; i!=noOfTempLayers ; i+=1)
    {
        solution[i] = solution[i] - (matrixLowerTriangle[i] * solution[(i - 1)]);
    }
    solution[bottomLayer] = solution[bottomLayer] / matrixDiagonal[bottomLayer];
    for (i=0 ; i!=bottomLayer ; i+=1)
    {
        j = bottomLayer - 1 - i;
        j_1 = j + 1;
        solution[j] = solution[j] / matrixDiagonal[j] - (matrixLowerTriangle[j_1] * solution[j_1]);
    }
    for (i=0 ; i!=noOfTempLayers ; i+=1)
    {
        soilTemperature[i] = solution[i];
    }
    for (i=0 ; i!=noOfSoilLayers ; i+=1)
    {
        volumeMatrixOld[i] = volumeMatrix[i];
    }
    volumeMatrixOld[groundLayer] = volumeMatrix[groundLayer];
    volumeMatrixOld[bottomLayer] = volumeMatrix[bottomLayer];
    s.setsoilTemperature(soilTemperature);
    s.setV(V);
    s.setB(B);
    s.setvolumeMatrix(volumeMatrix);
    s.setvolumeMatrixOld(volumeMatrixOld);
    s.setmatrixPrimaryDiagonal(matrixPrimaryDiagonal);
    s.setmatrixSecondaryDiagonal(matrixSecondaryDiagonal);
    s.setheatConductivity(heatConductivity);
    s.setheatConductivityMean(heatConductivityMean);
    s.setheatCapacity(heatCapacity);
}