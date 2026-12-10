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
///  This class encapsulates the SoilTemperatureComponent
/// </summary>
[Serializable]
[PresenterName("UserInterface.Presenters.PropertyPresenter")]
[ViewName("UserInterface.Views.PropertyView")]
[ValidParent(ParentType = typeof(Zone))]
class SoilTemperatureWrapper :  Model
{
    [Link] Clock clock = null;
    //[Link] Weather weather = null; // other links

    private SoilTemperatureState s;
    private SoilTemperatureState s1;
    private SoilTemperatureRate r;
    private SoilTemperatureAuxiliary a;
    private SoilTemperatureExogenous ex;
    private SoilTemperatureComponent soiltemperatureComponent;

    /// <summary>
    ///  The constructor of the Wrapper of the SoilTemperatureComponent
    /// </summary>
    public SoilTemperatureWrapper()
    {
        s = new SoilTemperatureState();
        s1 = new SoilTemperatureState();
        r = new SoilTemperatureRate();
        a = new SoilTemperatureAuxiliary();
        ex = new SoilTemperatureExogenous();
        soiltemperatureComponent = new SoilTemperatureComponent();
    }

    /// <summary>
    ///  The get method of the soilSurfaceTemperature of previous day output variable
    /// </summary>
    [Description("soilSurfaceTemperature of previous day")]
    [Units("°C")]
    public double soilSurfaceTemperature{ get { return s.soilSurfaceTemperature;}} 
     

    /// <summary>
    ///  The get method of the soilTemperature output variable
    /// </summary>
    [Description("soilTemperature")]
    [Units("°C")]
    public double[] soilTemperature{ get { return s.soilTemperature;}} 
     

    /// <summary>
    ///  The get method of the V output variable
    /// </summary>
    [Description("V")]
    [Units("°C")]
    public double[] V{ get { return s.V;}} 
     

    /// <summary>
    ///  The get method of the B output variable
    /// </summary>
    [Description("B")]
    [Units("°C")]
    public double[] B{ get { return s.B;}} 
     

    /// <summary>
    ///  The get method of the volumeMatrix output variable
    /// </summary>
    [Description("volumeMatrix")]
    [Units("°C")]
    public double[] volumeMatrix{ get { return s.volumeMatrix;}} 
     

    /// <summary>
    ///  The get method of the volumeMatrixOld output variable
    /// </summary>
    [Description("volumeMatrixOld")]
    [Units("°C")]
    public double[] volumeMatrixOld{ get { return s.volumeMatrixOld;}} 
     

    /// <summary>
    ///  The get method of the matrixPrimaryDiagonal output variable
    /// </summary>
    [Description("matrixPrimaryDiagonal")]
    [Units("°C")]
    public double[] matrixPrimaryDiagonal{ get { return s.matrixPrimaryDiagonal;}} 
     

    /// <summary>
    ///  The get method of the matrixSecondaryDiagonal output variable
    /// </summary>
    [Description("matrixSecondaryDiagonal")]
    [Units("°C")]
    public double[] matrixSecondaryDiagonal{ get { return s.matrixSecondaryDiagonal;}} 
     

    /// <summary>
    ///  The get method of the heatConductivity output variable
    /// </summary>
    [Description("heatConductivity")]
    [Units("°C")]
    public double[] heatConductivity{ get { return s.heatConductivity;}} 
     

    /// <summary>
    ///  The get method of the heatConductivityMean output variable
    /// </summary>
    [Description("heatConductivityMean")]
    [Units("°C")]
    public double[] heatConductivityMean{ get { return s.heatConductivityMean;}} 
     

    /// <summary>
    ///  The get method of the heatCapacity output variable
    /// </summary>
    [Description("heatCapacity")]
    [Units("°C")]
    public double[] heatCapacity{ get { return s.heatCapacity;}} 
     

    /// <summary>
    ///  The Constructor copy of the wrapper of the SoilTemperatureComponent
    /// </summary>
    /// <param name="toCopy"></param>
    /// <param name="copyAll"></param>
    public SoilTemperatureWrapper(SoilTemperatureWrapper toCopy, bool copyAll) 
    {
        s = (toCopy.s != null) ? new SoilTemperatureState(toCopy.s, copyAll) : null;
        r = (toCopy.r != null) ? new SoilTemperatureRate(toCopy.r, copyAll) : null;
        a = (toCopy.a != null) ? new SoilTemperatureAuxiliary(toCopy.a, copyAll) : null;
        ex = (toCopy.ex != null) ? new SoilTemperatureExogenous(toCopy.ex, copyAll) : null;
        if (copyAll)
        {
            soiltemperatureComponent = (toCopy.soiltemperatureComponent != null) ? new SoilTemperatureComponent(toCopy.soiltemperatureComponent) : null;
        }
    }

    /// <summary>
    ///  The Initialization method of the wrapper of the SoilTemperatureComponent
    /// </summary>
    public void Init(){
        setExogenous();
        loadParameters();
        soiltemperatureComponent.Init(s, s1, r, a, ex);
    }

    /// <summary>
    ///  Load parameters of the wrapper of the SoilTemperatureComponent
    /// </summary>
    private void loadParameters()
    {
        soiltemperatureComponent.dampingFactor = 0.8; 
        soiltemperatureComponent.timeStep = 1.0; 
        soiltemperatureComponent.soilMoistureConst = null; // To be modified
        soiltemperatureComponent.baseTemp = 9.5; 
        soiltemperatureComponent.initialSurfaceTemp = 10.0; 
        soiltemperatureComponent.densityAir = 1.25; 
        soiltemperatureComponent.specificHeatCapacityAir = 1005.0; 
        soiltemperatureComponent.densityHumus = 1300.0; 
        soiltemperatureComponent.specificHeatCapacityHumus = 1920.0; 
        soiltemperatureComponent.densityWater = 1000.0; 
        soiltemperatureComponent.specificHeatCapacityWater = 4192.0; 
        soiltemperatureComponent.quartzRawDensity = 2650.0; 
        soiltemperatureComponent.specificHeatCapacityQuartz = 750.0; 
        soiltemperatureComponent.nTau = 0.65; 
        soiltemperatureComponent.noOfTempLayers = 22; 
        soiltemperatureComponent.noOfTempLayersPlus1 = 23; 
        soiltemperatureComponent.noOfSoilLayers = 20; 
        soiltemperatureComponent.layerThickness = null; // To be modified
        soiltemperatureComponent.soilBulkDensity = null; // To be modified
        soiltemperatureComponent.saturation = null; // To be modified
        soiltemperatureComponent.soilOrganicMatter = null; // To be modified
    }

    /// <summary>
    ///  Set exogenous variables of the wrapper of the SoilTemperatureComponent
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
        soiltemperatureComponent.CalculateModel(s,s1, r, a, ex);
    }

}