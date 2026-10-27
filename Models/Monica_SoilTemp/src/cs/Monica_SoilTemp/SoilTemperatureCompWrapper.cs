using System;
using System.Collections.Generic;
using System.Linq;
class SoilTemperatureCompWrapper
{
    private SoilTemperatureCompState s;
    private SoilTemperatureCompState s1;
    private SoilTemperatureCompRate r;
    private SoilTemperatureCompAuxiliary a;
    private SoilTemperatureCompExogenous ex;
    private SoilTemperatureCompComponent soiltemperaturecompComponent;

    public SoilTemperatureCompWrapper()
    {
        s = new SoilTemperatureCompState();
        r = new SoilTemperatureCompRate();
        a = new SoilTemperatureCompAuxiliary();
        ex = new SoilTemperatureCompExogenous();
        soiltemperaturecompComponent = new SoilTemperatureCompComponent();
        loadParameters();
    }

        double dampingFactor;
    double timeStep;
    double[] soilMoistureConst =  new double [100];
    double baseTemp;
    double initialSurfaceTemp;
    double densityAir;
    double specificHeatCapacityAir;
    double densityHumus;
    double specificHeatCapacityHumus;
    double densityWater;
    double specificHeatCapacityWater;
    double quartzRawDensity;
    double specificHeatCapacityQuartz;
    double nTau;
    int noOfTempLayers;
    int noOfTempLayersPlus1;
    int noOfSoilLayers;
    double[] layerThickness =  new double [100];
    double[] soilBulkDensity =  new double [100];
    double[] saturation =  new double [100];
    double[] soilOrganicMatter =  new double [100];

    public double soilSurfaceTemperature{ get { return s.soilSurfaceTemperature;}} 
     
    public double[] soilTemperature{ get { return s.soilTemperature;}} 
     

    public SoilTemperatureCompWrapper(SoilTemperatureCompWrapper toCopy, bool copyAll) : this()
    {
        s = (toCopy.s != null) ? new SoilTemperatureCompState(toCopy.s, copyAll) : null;
        r = (toCopy.r != null) ? new SoilTemperatureCompRate(toCopy.r, copyAll) : null;
        a = (toCopy.a != null) ? new SoilTemperatureCompAuxiliary(toCopy.a, copyAll) : null;
        ex = (toCopy.ex != null) ? new SoilTemperatureCompExogenous(toCopy.ex, copyAll) : null;
        if (copyAll)
        {
            soiltemperaturecompComponent = (toCopy.soiltemperaturecompComponent != null) ? new SoilTemperatureCompComponent(toCopy.soiltemperaturecompComponent) : null;
        }
    }

    public void Init(){
        setExogenous();
        loadParameters();
        soiltemperaturecompComponent.Init(s, s1, r, a, ex);
    }

    private void loadParameters()
    {
        soiltemperaturecompComponent.dampingFactor = 0.8; 
        soiltemperaturecompComponent.timeStep = 1.0; 
        soiltemperaturecompComponent.soilMoistureConst = null; // To be modified
        soiltemperaturecompComponent.baseTemp = 9.5; 
        soiltemperaturecompComponent.initialSurfaceTemp = 10.0; 
        soiltemperaturecompComponent.densityAir = 1.25; 
        soiltemperaturecompComponent.specificHeatCapacityAir = 1005.0; 
        soiltemperaturecompComponent.densityHumus = 1300.0; 
        soiltemperaturecompComponent.specificHeatCapacityHumus = 1920.0; 
        soiltemperaturecompComponent.densityWater = 1000.0; 
        soiltemperaturecompComponent.specificHeatCapacityWater = 4192.0; 
        soiltemperaturecompComponent.quartzRawDensity = 2650.0; 
        soiltemperaturecompComponent.specificHeatCapacityQuartz = 750.0; 
        soiltemperaturecompComponent.nTau = 0.65; 
        soiltemperaturecompComponent.noOfTempLayers = 22; 
        soiltemperaturecompComponent.noOfTempLayersPlus1 = 23; 
        soiltemperaturecompComponent.noOfSoilLayers = 20; 
        soiltemperaturecompComponent.layerThickness = null; // To be modified
        soiltemperaturecompComponent.soilBulkDensity = null; // To be modified
        soiltemperaturecompComponent.saturation = null; // To be modified
        soiltemperaturecompComponent.soilOrganicMatter = null; // To be modified
    }

    private void setExogenous()
    {
        ex.tmin = null; // To be modified
        ex.tmax = null; // To be modified
        ex.globrad = null; // To be modified
        ex.soilCoverage = null; // To be modified
        ex.soilSurfaceTemperatureBelowSnow = null; // To be modified
        ex.hasSnowCover = null; // To be modified
    }

    public void EstimateSoilTemperatureComp(double noSnowSoilSurfaceTemperature, double tmin, double tmax, double globrad, double soilCoverage, double soilSurfaceTemperatureBelowSnow, bool hasSnowCover)
    {
        a.noSnowSoilSurfaceTemperature = noSnowSoilSurfaceTemperature;
        ex.tmin = tmin;
        ex.tmax = tmax;
        ex.globrad = globrad;
        ex.soilCoverage = soilCoverage;
        ex.soilSurfaceTemperatureBelowSnow = soilSurfaceTemperatureBelowSnow;
        ex.hasSnowCover = hasSnowCover;
        soiltemperaturecompComponent.CalculateModel(s,s1, r, a, ex);
    }

}