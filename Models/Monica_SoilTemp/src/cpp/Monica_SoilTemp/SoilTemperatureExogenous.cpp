#include "SoilTemperatureExogenous.h"
using namespace Monica_SoilTemp;

SoilTemperatureExogenous::SoilTemperatureExogenous() {}

double SoilTemperatureExogenous::gettmin() { return this->tmin; }
double SoilTemperatureExogenous::gettmax() { return this->tmax; }
double SoilTemperatureExogenous::getglobrad() { return this->globrad; }
double SoilTemperatureExogenous::getsoilCoverage() { return this->soilCoverage; }
double SoilTemperatureExogenous::getsoilSurfaceTemperatureBelowSnow() { return this->soilSurfaceTemperatureBelowSnow; }
bool SoilTemperatureExogenous::gethasSnowCover() { return this->hasSnowCover; }

void SoilTemperatureExogenous::settmin(double _tmin) { this->tmin = _tmin; }
void SoilTemperatureExogenous::settmax(double _tmax) { this->tmax = _tmax; }
void SoilTemperatureExogenous::setglobrad(double _globrad) { this->globrad = _globrad; }
void SoilTemperatureExogenous::setsoilCoverage(double _soilCoverage) { this->soilCoverage = _soilCoverage; }
void SoilTemperatureExogenous::setsoilSurfaceTemperatureBelowSnow(double _soilSurfaceTemperatureBelowSnow) { this->soilSurfaceTemperatureBelowSnow = _soilSurfaceTemperatureBelowSnow; }
void SoilTemperatureExogenous::sethasSnowCover(bool _hasSnowCover) { this->hasSnowCover = _hasSnowCover; }