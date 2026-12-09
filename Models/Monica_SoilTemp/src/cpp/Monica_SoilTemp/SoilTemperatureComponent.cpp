#include "SoilTemperatureComponent.h"
using namespace Monica_SoilTemp;
SoilTemperatureComponent::SoilTemperatureComponent()
{
       
}


double SoilTemperatureComponent::getdampingFactor(){ return this->dampingFactor; }
double SoilTemperatureComponent::gettimeStep(){ return this->timeStep; }
std::vector<double> & SoilTemperatureComponent::getsoilMoistureConst(){ return this->soilMoistureConst; }
double SoilTemperatureComponent::getbaseTemp(){ return this->baseTemp; }
double SoilTemperatureComponent::getinitialSurfaceTemp(){ return this->initialSurfaceTemp; }
double SoilTemperatureComponent::getdensityAir(){ return this->densityAir; }
double SoilTemperatureComponent::getspecificHeatCapacityAir(){ return this->specificHeatCapacityAir; }
double SoilTemperatureComponent::getdensityHumus(){ return this->densityHumus; }
double SoilTemperatureComponent::getspecificHeatCapacityHumus(){ return this->specificHeatCapacityHumus; }
double SoilTemperatureComponent::getdensityWater(){ return this->densityWater; }
double SoilTemperatureComponent::getspecificHeatCapacityWater(){ return this->specificHeatCapacityWater; }
double SoilTemperatureComponent::getquartzRawDensity(){ return this->quartzRawDensity; }
double SoilTemperatureComponent::getspecificHeatCapacityQuartz(){ return this->specificHeatCapacityQuartz; }
double SoilTemperatureComponent::getnTau(){ return this->nTau; }
int SoilTemperatureComponent::getnoOfTempLayers(){ return this->noOfTempLayers; }
int SoilTemperatureComponent::getnoOfTempLayersPlus1(){ return this->noOfTempLayersPlus1; }
int SoilTemperatureComponent::getnoOfSoilLayers(){ return this->noOfSoilLayers; }
std::vector<double> & SoilTemperatureComponent::getlayerThickness(){ return this->layerThickness; }
std::vector<double> & SoilTemperatureComponent::getsoilBulkDensity(){ return this->soilBulkDensity; }
std::vector<double> & SoilTemperatureComponent::getsaturation(){ return this->saturation; }
std::vector<double> & SoilTemperatureComponent::getsoilOrganicMatter(){ return this->soilOrganicMatter; }

void SoilTemperatureComponent::setdampingFactor(double _dampingFactor)
{
    _NoSnowSoilSurfaceTemperature.setdampingFactor(_dampingFactor);
}
void SoilTemperatureComponent::settimeStep(double _timeStep)
{
    _SoilLayerTemperature.settimeStep(_timeStep);
}
void SoilTemperatureComponent::setsoilMoistureConst(const std::vector<double> & _soilMoistureConst)
{
    _SoilLayerTemperature.setsoilMoistureConst(_soilMoistureConst);
}
void SoilTemperatureComponent::setbaseTemp(double _baseTemp)
{
    _SoilLayerTemperature.setbaseTemp(_baseTemp);
}
void SoilTemperatureComponent::setinitialSurfaceTemp(double _initialSurfaceTemp)
{
    _SoilLayerTemperature.setinitialSurfaceTemp(_initialSurfaceTemp);
}
void SoilTemperatureComponent::setdensityAir(double _densityAir)
{
    _SoilLayerTemperature.setdensityAir(_densityAir);
}
void SoilTemperatureComponent::setspecificHeatCapacityAir(double _specificHeatCapacityAir)
{
    _SoilLayerTemperature.setspecificHeatCapacityAir(_specificHeatCapacityAir);
}
void SoilTemperatureComponent::setdensityHumus(double _densityHumus)
{
    _SoilLayerTemperature.setdensityHumus(_densityHumus);
}
void SoilTemperatureComponent::setspecificHeatCapacityHumus(double _specificHeatCapacityHumus)
{
    _SoilLayerTemperature.setspecificHeatCapacityHumus(_specificHeatCapacityHumus);
}
void SoilTemperatureComponent::setdensityWater(double _densityWater)
{
    _SoilLayerTemperature.setdensityWater(_densityWater);
}
void SoilTemperatureComponent::setspecificHeatCapacityWater(double _specificHeatCapacityWater)
{
    _SoilLayerTemperature.setspecificHeatCapacityWater(_specificHeatCapacityWater);
}
void SoilTemperatureComponent::setquartzRawDensity(double _quartzRawDensity)
{
    _SoilLayerTemperature.setquartzRawDensity(_quartzRawDensity);
}
void SoilTemperatureComponent::setspecificHeatCapacityQuartz(double _specificHeatCapacityQuartz)
{
    _SoilLayerTemperature.setspecificHeatCapacityQuartz(_specificHeatCapacityQuartz);
}
void SoilTemperatureComponent::setnTau(double _nTau)
{
    _SoilLayerTemperature.setnTau(_nTau);
}
void SoilTemperatureComponent::setnoOfTempLayers(int _noOfTempLayers)
{
    _SoilLayerTemperature.setnoOfTempLayers(_noOfTempLayers);
}
void SoilTemperatureComponent::setnoOfTempLayersPlus1(int _noOfTempLayersPlus1)
{
    _SoilLayerTemperature.setnoOfTempLayersPlus1(_noOfTempLayersPlus1);
}
void SoilTemperatureComponent::setnoOfSoilLayers(int _noOfSoilLayers)
{
    _SoilLayerTemperature.setnoOfSoilLayers(_noOfSoilLayers);
}
void SoilTemperatureComponent::setlayerThickness(const std::vector<double> & _layerThickness)
{
    _SoilLayerTemperature.setlayerThickness(_layerThickness);
}
void SoilTemperatureComponent::setsoilBulkDensity(const std::vector<double> & _soilBulkDensity)
{
    _SoilLayerTemperature.setsoilBulkDensity(_soilBulkDensity);
}
void SoilTemperatureComponent::setsaturation(const std::vector<double> & _saturation)
{
    _SoilLayerTemperature.setsaturation(_saturation);
}
void SoilTemperatureComponent::setsoilOrganicMatter(const std::vector<double> & _soilOrganicMatter)
{
    _SoilLayerTemperature.setsoilOrganicMatter(_soilOrganicMatter);
}
void SoilTemperatureComponent::Calculate_Model(SoilTemperatureState &s, SoilTemperatureState &s1, SoilTemperatureRate &r, SoilTemperatureAuxiliary &a, SoilTemperatureExogenous &ex)
{
    _NoSnowSoilSurfaceTemperature.Calculate_Model(s, s1, r, a, ex);
    a.setnoSnowSoilSurfaceTemperature(s.getsoilSurfaceTemperature());
    _WithSnowSoilSurfaceTemperature.Calculate_Model(s, s1, r, a, ex);
    _SoilLayerTemperature.Calculate_Model(s, s1, r, a, ex);
}
SoilTemperatureComponent::SoilTemperatureComponent(SoilTemperatureComponent& toCopy)
{
    dampingFactor = toCopy.getdampingFactor();
    timeStep = toCopy.gettimeStep();
    for (int i = 0; i < noOfSoilLayers; i++)
{
    soilMoistureConst[i] = toCopy.getsoilMoistureConst()[i];
}

    baseTemp = toCopy.getbaseTemp();
    initialSurfaceTemp = toCopy.getinitialSurfaceTemp();
    densityAir = toCopy.getdensityAir();
    specificHeatCapacityAir = toCopy.getspecificHeatCapacityAir();
    densityHumus = toCopy.getdensityHumus();
    specificHeatCapacityHumus = toCopy.getspecificHeatCapacityHumus();
    densityWater = toCopy.getdensityWater();
    specificHeatCapacityWater = toCopy.getspecificHeatCapacityWater();
    quartzRawDensity = toCopy.getquartzRawDensity();
    specificHeatCapacityQuartz = toCopy.getspecificHeatCapacityQuartz();
    nTau = toCopy.getnTau();
    noOfTempLayers = toCopy.getnoOfTempLayers();
    noOfTempLayersPlus1 = toCopy.getnoOfTempLayersPlus1();
    noOfSoilLayers = toCopy.getnoOfSoilLayers();
    for (int i = 0; i < noOfTempLayers; i++)
{
    layerThickness[i] = toCopy.getlayerThickness()[i];
}

    for (int i = 0; i < noOfSoilLayers; i++)
{
    soilBulkDensity[i] = toCopy.getsoilBulkDensity()[i];
}

    for (int i = 0; i < noOfSoilLayers; i++)
{
    saturation[i] = toCopy.getsaturation()[i];
}

    for (int i = 0; i < noOfSoilLayers; i++)
{
    soilOrganicMatter[i] = toCopy.getsoilOrganicMatter()[i];
}

}


void SoilTemperatureComponent::Init(SoilTemperatureState &s, SoilTemperatureState &s1, SoilTemperatureRate &r, SoilTemperatureAuxiliary &a, SoilTemperatureExogenous &ex)
{
    _SoilLayerTemperature.Init(s, s1, r, a, ex);
}
