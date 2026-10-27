#pragma once
#define _USE_MATH_DEFINES
#include <cmath>
#include <iostream>
#include <vector>
#include <string>
namespace Monica_SoilTemp {
class SoilTemperatureCompAuxiliary
{
    private:
        double noSnowSoilSurfaceTemperature ;
    public:
        SoilTemperatureCompAuxiliary();
        double getnoSnowSoilSurfaceTemperature();
        void setnoSnowSoilSurfaceTemperature(double _noSnowSoilSurfaceTemperature);

};
}
