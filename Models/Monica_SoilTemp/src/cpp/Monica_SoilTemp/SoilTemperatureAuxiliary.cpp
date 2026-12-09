#include "SoilTemperatureAuxiliary.h"
using namespace Monica_SoilTemp;


SoilTemperatureAuxiliary::SoilTemperatureAuxiliary() {}

double SoilTemperatureAuxiliary::getnoSnowSoilSurfaceTemperature() { return this->noSnowSoilSurfaceTemperature; }

void SoilTemperatureAuxiliary::setnoSnowSoilSurfaceTemperature(double _noSnowSoilSurfaceTemperature) { this->noSnowSoilSurfaceTemperature = _noSnowSoilSurfaceTemperature; }