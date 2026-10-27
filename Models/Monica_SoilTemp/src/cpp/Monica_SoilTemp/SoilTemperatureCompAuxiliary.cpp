#include "SoilTemperatureCompAuxiliary.h"
using namespace Monica_SoilTemp;


SoilTemperatureCompAuxiliary::SoilTemperatureCompAuxiliary() {}

double SoilTemperatureCompAuxiliary::getnoSnowSoilSurfaceTemperature() { return this->noSnowSoilSurfaceTemperature; }

void SoilTemperatureCompAuxiliary::setnoSnowSoilSurfaceTemperature(double _noSnowSoilSurfaceTemperature) { this->noSnowSoilSurfaceTemperature = _noSnowSoilSurfaceTemperature; }