#pragma once
#define _USE_MATH_DEFINES
#include <cmath>
#include <iostream>
#include <vector>
#include <string>
namespace Monica_SoilTemp {
class SoilTemperatureAuxiliary
{
    private:
        double noSnowSoilSurfaceTemperature ;
    public:
        SoilTemperatureAuxiliary();
        double getnoSnowSoilSurfaceTemperature();
        void setnoSnowSoilSurfaceTemperature(double _noSnowSoilSurfaceTemperature);

};
}
