using APSIM.Shared.Utilities;
using Models.Climate;
using Models.Core;
using Models.Interfaces;
using Models.PMF;
using Models.Soils;
using Models.Surface;
using System;
using System.Collections.Generic;
using System.Linq;
namespace Models.Crop2ML;

/// <summary>
///  This class encapsulates the SoilTemperatureCompComponent
/// </summary>
[Serializable]
[PresenterName("UserInterface.Presenters.PropertyPresenter")]
[ViewName("UserInterface.Views.PropertyView")]
[ValidParent(ParentType = typeof(Zone))]
class SoilTemperatureCompWrapper :  Model
{
    [Link] Clock clock = null;
    //[Link] Weather weather = null; // other links

    private SoilTemperatureCompState s;
    private SoilTemperatureCompState s1;
    private SoilTemperatureCompRate r;
    private SoilTemperatureCompAuxiliary a;
    private SoilTemperatureCompExogenous ex;
    private SoilTemperatureCompComponent soiltemperaturecompComponent;

    /// <summary>
    ///  The constructor of the Wrapper of the SoilTemperatureCompComponent
    /// </summary>
    public SoilTemperatureCompWrapper()
    {
        s = new SoilTemperatureCompState();
        s1 = new SoilTemperatureCompState();
        r = new SoilTemperatureCompRate();
        a = new SoilTemperatureCompAuxiliary();
        ex = new SoilTemperatureCompExogenous();
        soiltemperaturecompComponent = new SoilTemperatureCompComponent();
    }

    /// <summary>
    ///  The get method of the soilSurfaceTemperature output variable
    /// </summary>
    [Description("soilSurfaceTemperature")]
    [Units("°C")]
    public double soilSurfaceTemperature{ get { return s.soilSurfaceTemperature;}} 
     

    /// <summary>
    ///  The get method of the soilTemperature next day output variable
    /// </summary>
    [Description("soilTemperature next day")]
    [Units("°C")]
    public double[] soilTemperature{ get { return s.soilTemperature;}} 
     

    /// <summary>
    ///  The Constructor copy of the wrapper of the SoilTemperatureCompComponent
    /// </summary>
    /// <param name="toCopy"></param>
    /// <param name="copyAll"></param>
    public SoilTemperatureCompWrapper(SoilTemperatureCompWrapper toCopy, bool copyAll) 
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

    /// <summary>
    ///  The Initialization method of the wrapper of the SoilTemperatureCompComponent
    /// </summary>
    public void Init(){
        setExogenous();
        loadParameters();
        soiltemperaturecompComponent.Init(s, s1, r, a, ex);
    }

    /// <summary>
    ///  Load parameters of the wrapper of the SoilTemperatureCompComponent
    /// </summary>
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

    /// <summary>
    ///  Set exogenous variables of the wrapper of the SoilTemperatureCompComponent
    /// </summary>
    private void setExogenous()
    {
        ex.tmin = null; // To be modified
        ex.tmax = null; // To be modified
        ex.globrad = null; // To be modified
        ex.soilCoverage = null; // To be modified
        ex.soilSurfaceTemperatureBelowSnow = null; // To be modified
        ex.hasSnowCover = null; // To be modified
    }

    [EventSubscribe("Crop2MLProcess")]
    public void CalculateModel(object sender, EventArgs e)
    {
        if (clock.Today == clock.StartDate)
        {
            Init();
        }
        setExogenous();
        soiltemperaturecompComponent.CalculateModel(s,s1, r, a, ex);
    }

}