
#pragma once
#define _USE_MATH_DEFINES
#include <cmath>
#include <iostream>
#include <vector>
#include <string>
#include "SoilTemperatureState.h"
#include "SoilTemperatureRate.h"
#include "SoilTemperatureAuxiliary.h"
#include "SoilTemperatureExogenous.h"
namespace Monica_SoilTemp {
class NoSnowSoilSurfaceTemperature
{
    private:
        double dampingFactor ;
    public:
        NoSnowSoilSurfaceTemperature();
        void Calculate_Model(SoilTemperatureState &s, SoilTemperatureState &s1, SoilTemperatureRate &r, SoilTemperatureAuxiliary &a, SoilTemperatureExogenous &ex);
        double getdampingFactor();
        void setdampingFactor(double _dampingFactor);

};
}
