#include "SoilTemperatureState.h"
using namespace Monica_SoilTemp;

SoilTemperatureState::SoilTemperatureState() {}

std::vector<double> & SoilTemperatureState::getV() { return this->V; }
std::vector<double> & SoilTemperatureState::getB() { return this->B; }
std::vector<double> & SoilTemperatureState::getvolumeMatrix() { return this->volumeMatrix; }
std::vector<double> & SoilTemperatureState::getvolumeMatrixOld() { return this->volumeMatrixOld; }
std::vector<double> & SoilTemperatureState::getmatrixPrimaryDiagonal() { return this->matrixPrimaryDiagonal; }
std::vector<double> & SoilTemperatureState::getmatrixSecondaryDiagonal() { return this->matrixSecondaryDiagonal; }
std::vector<double> & SoilTemperatureState::getheatConductivity() { return this->heatConductivity; }
std::vector<double> & SoilTemperatureState::getheatConductivityMean() { return this->heatConductivityMean; }
std::vector<double> & SoilTemperatureState::getheatCapacity() { return this->heatCapacity; }
std::vector<double> & SoilTemperatureState::getsolution() { return this->solution; }
std::vector<double> & SoilTemperatureState::getmatrixDiagonal() { return this->matrixDiagonal; }
std::vector<double> & SoilTemperatureState::getmatrixLowerTriangle() { return this->matrixLowerTriangle; }
std::vector<double> & SoilTemperatureState::getheatFlow() { return this->heatFlow; }
double SoilTemperatureState::getsoilSurfaceTemperature() { return this->soilSurfaceTemperature; }
std::vector<double> & SoilTemperatureState::getsoilTemperature() { return this->soilTemperature; }

void SoilTemperatureState::setV(std::vector<double> const &_V){
    this->V = _V;
}
void SoilTemperatureState::setB(std::vector<double> const &_B){
    this->B = _B;
}
void SoilTemperatureState::setvolumeMatrix(std::vector<double> const &_volumeMatrix){
    this->volumeMatrix = _volumeMatrix;
}
void SoilTemperatureState::setvolumeMatrixOld(std::vector<double> const &_volumeMatrixOld){
    this->volumeMatrixOld = _volumeMatrixOld;
}
void SoilTemperatureState::setmatrixPrimaryDiagonal(std::vector<double> const &_matrixPrimaryDiagonal){
    this->matrixPrimaryDiagonal = _matrixPrimaryDiagonal;
}
void SoilTemperatureState::setmatrixSecondaryDiagonal(std::vector<double> const &_matrixSecondaryDiagonal){
    this->matrixSecondaryDiagonal = _matrixSecondaryDiagonal;
}
void SoilTemperatureState::setheatConductivity(std::vector<double> const &_heatConductivity){
    this->heatConductivity = _heatConductivity;
}
void SoilTemperatureState::setheatConductivityMean(std::vector<double> const &_heatConductivityMean){
    this->heatConductivityMean = _heatConductivityMean;
}
void SoilTemperatureState::setheatCapacity(std::vector<double> const &_heatCapacity){
    this->heatCapacity = _heatCapacity;
}
void SoilTemperatureState::setsolution(std::vector<double> const &_solution){
    this->solution = _solution;
}
void SoilTemperatureState::setmatrixDiagonal(std::vector<double> const &_matrixDiagonal){
    this->matrixDiagonal = _matrixDiagonal;
}
void SoilTemperatureState::setmatrixLowerTriangle(std::vector<double> const &_matrixLowerTriangle){
    this->matrixLowerTriangle = _matrixLowerTriangle;
}
void SoilTemperatureState::setheatFlow(std::vector<double> const &_heatFlow){
    this->heatFlow = _heatFlow;
}
void SoilTemperatureState::setsoilSurfaceTemperature(double _soilSurfaceTemperature) { this->soilSurfaceTemperature = _soilSurfaceTemperature; }
void SoilTemperatureState::setsoilTemperature(std::vector<double> const &_soilTemperature){
    this->soilTemperature = _soilTemperature;
}