using Models.Core;
using Models.Utilities;
using System; 
namespace Models.Crop2ML;
     

/// <summary>
///  SoilTemperature component
/// </summary>
public class SoilTemperatureComponent 
{

    /// <summary>
    ///  constructor of SoilTemperature component
    /// </summary>
    public SoilTemperatureComponent() {}

    //Declaration of the associated strategies
    NoSnowSoilSurfaceTemperature _NoSnowSoilSurfaceTemperature = new NoSnowSoilSurfaceTemperature();
    WithSnowSoilSurfaceTemperature _WithSnowSoilSurfaceTemperature = new WithSnowSoilSurfaceTemperature();
    SoilLayerTemperature _SoilLayerTemperature = new SoilLayerTemperature();

    /// <summary>
    /// Gets and sets the dampingFactor
    /// </summary>
    [Description("dampingFactor")] 
    [Units("dimensionless")] 
    public double dampingFactor
    {
        get
        {
             return _NoSnowSoilSurfaceTemperature.dampingFactor; 
        }
        set
        {
            _NoSnowSoilSurfaceTemperature.dampingFactor = value;
        }
    }

    /// <summary>
    /// Gets and sets the timeStep
    /// </summary>
    [Description("timeStep")] 
    [Units("dimensionless")] 
    public double timeStep
    {
        get
        {
             return _SoilLayerTemperature.timeStep; 
        }
        set
        {
            _SoilLayerTemperature.timeStep = value;
        }
    }

    /// <summary>
    /// Gets and sets the constant soilmoisture during the model run
    /// </summary>
    [Description("constant soilmoisture during the model run")] 
    [Units("m**3/m**3")] 
    public double[] soilMoistureConst
    {
        get
        {
             return _SoilLayerTemperature.soilMoistureConst; 
        }
        set
        {
            _SoilLayerTemperature.soilMoistureConst = value;
        }
    }

    /// <summary>
    /// Gets and sets the baseTemperature
    /// </summary>
    [Description("baseTemperature")] 
    [Units("°C")] 
    public double baseTemp
    {
        get
        {
             return _SoilLayerTemperature.baseTemp; 
        }
        set
        {
            _SoilLayerTemperature.baseTemp = value;
        }
    }

    /// <summary>
    /// Gets and sets the initialSurfaceTemperature
    /// </summary>
    [Description("initialSurfaceTemperature")] 
    [Units("°C")] 
    public double initialSurfaceTemp
    {
        get
        {
             return _SoilLayerTemperature.initialSurfaceTemp; 
        }
        set
        {
            _SoilLayerTemperature.initialSurfaceTemp = value;
        }
    }

    /// <summary>
    /// Gets and sets the DensityAir
    /// </summary>
    [Description("DensityAir")] 
    [Units("kg/m**3")] 
    public double densityAir
    {
        get
        {
             return _SoilLayerTemperature.densityAir; 
        }
        set
        {
            _SoilLayerTemperature.densityAir = value;
        }
    }

    /// <summary>
    /// Gets and sets the SpecificHeatCapacityAir
    /// </summary>
    [Description("SpecificHeatCapacityAir")] 
    [Units("J/kg/K")] 
    public double specificHeatCapacityAir
    {
        get
        {
             return _SoilLayerTemperature.specificHeatCapacityAir; 
        }
        set
        {
            _SoilLayerTemperature.specificHeatCapacityAir = value;
        }
    }

    /// <summary>
    /// Gets and sets the DensityHumus
    /// </summary>
    [Description("DensityHumus")] 
    [Units("kg/m**3")] 
    public double densityHumus
    {
        get
        {
             return _SoilLayerTemperature.densityHumus; 
        }
        set
        {
            _SoilLayerTemperature.densityHumus = value;
        }
    }

    /// <summary>
    /// Gets and sets the SpecificHeatCapacityHumus
    /// </summary>
    [Description("SpecificHeatCapacityHumus")] 
    [Units("J/kg/K")] 
    public double specificHeatCapacityHumus
    {
        get
        {
             return _SoilLayerTemperature.specificHeatCapacityHumus; 
        }
        set
        {
            _SoilLayerTemperature.specificHeatCapacityHumus = value;
        }
    }

    /// <summary>
    /// Gets and sets the DensityWater
    /// </summary>
    [Description("DensityWater")] 
    [Units("kg/m**3")] 
    public double densityWater
    {
        get
        {
             return _SoilLayerTemperature.densityWater; 
        }
        set
        {
            _SoilLayerTemperature.densityWater = value;
        }
    }

    /// <summary>
    /// Gets and sets the SpecificHeatCapacityWater
    /// </summary>
    [Description("SpecificHeatCapacityWater")] 
    [Units("J/kg/K")] 
    public double specificHeatCapacityWater
    {
        get
        {
             return _SoilLayerTemperature.specificHeatCapacityWater; 
        }
        set
        {
            _SoilLayerTemperature.specificHeatCapacityWater = value;
        }
    }

    /// <summary>
    /// Gets and sets the QuartzRawDensity
    /// </summary>
    [Description("QuartzRawDensity")] 
    [Units("kg/m**3")] 
    public double quartzRawDensity
    {
        get
        {
             return _SoilLayerTemperature.quartzRawDensity; 
        }
        set
        {
            _SoilLayerTemperature.quartzRawDensity = value;
        }
    }

    /// <summary>
    /// Gets and sets the SpecificHeatCapacityQuartz
    /// </summary>
    [Description("SpecificHeatCapacityQuartz")] 
    [Units("J/kg/K")] 
    public double specificHeatCapacityQuartz
    {
        get
        {
             return _SoilLayerTemperature.specificHeatCapacityQuartz; 
        }
        set
        {
            _SoilLayerTemperature.specificHeatCapacityQuartz = value;
        }
    }

    /// <summary>
    /// Gets and sets the NTau
    /// </summary>
    [Description("NTau")] 
    [Units("?")] 
    public double nTau
    {
        get
        {
             return _SoilLayerTemperature.nTau; 
        }
        set
        {
            _SoilLayerTemperature.nTau = value;
        }
    }

    /// <summary>
    /// Gets and sets the noOfTempLayers=noOfSoilLayers+2
    /// </summary>
    [Description("noOfTempLayers=noOfSoilLayers+2")] 
    [Units("dimensionless")] 
    public int noOfTempLayers
    {
        get
        {
             return _SoilLayerTemperature.noOfTempLayers; 
        }
        set
        {
            _SoilLayerTemperature.noOfTempLayers = value;
        }
    }

    /// <summary>
    /// Gets and sets the for matrixSecondaryDiagonal
    /// </summary>
    [Description("for matrixSecondaryDiagonal")] 
    [Units("dimensionless")] 
    public int noOfTempLayersPlus1
    {
        get
        {
             return _SoilLayerTemperature.noOfTempLayersPlus1; 
        }
        set
        {
            _SoilLayerTemperature.noOfTempLayersPlus1 = value;
        }
    }

    /// <summary>
    /// Gets and sets the noOfSoilLayers
    /// </summary>
    [Description("noOfSoilLayers")] 
    [Units("dimensionless")] 
    public int noOfSoilLayers
    {
        get
        {
             return _SoilLayerTemperature.noOfSoilLayers; 
        }
        set
        {
            _SoilLayerTemperature.noOfSoilLayers = value;
        }
    }

    /// <summary>
    /// Gets and sets the layerThickness; the ground and bottom layer (the last two) get 2 * the last soil layer's and 1 m
    /// </summary>
    [Description("layerThickness; the ground and bottom layer (the last two) get 2 * the last soil layer's and 1 m")] 
    [Units("m")] 
    public double[] layerThickness
    {
        get
        {
             return _SoilLayerTemperature.layerThickness; 
        }
        set
        {
            _SoilLayerTemperature.layerThickness = value;
        }
    }

    /// <summary>
    /// Gets and sets the bulkDensity
    /// </summary>
    [Description("bulkDensity")] 
    [Units("kg/m**3")] 
    public double[] soilBulkDensity
    {
        get
        {
             return _SoilLayerTemperature.soilBulkDensity; 
        }
        set
        {
            _SoilLayerTemperature.soilBulkDensity = value;
        }
    }

    /// <summary>
    /// Gets and sets the saturation
    /// </summary>
    [Description("saturation")] 
    [Units("m**3/m**3")] 
    public double[] saturation
    {
        get
        {
             return _SoilLayerTemperature.saturation; 
        }
        set
        {
            _SoilLayerTemperature.saturation = value;
        }
    }

    /// <summary>
    /// Gets and sets the soilOrganicMatter
    /// </summary>
    [Description("soilOrganicMatter")] 
    [Units("m**3/m**3")] 
    public double[] soilOrganicMatter
    {
        get
        {
             return _SoilLayerTemperature.soilOrganicMatter; 
        }
        set
        {
            _SoilLayerTemperature.soilOrganicMatter = value;
        }
    }

    /// <summary>
    /// Algorithm of SoilTemperature component
    /// </summary>
    public void CalculateModel(SoilTemperatureState s,SoilTemperatureState s1,SoilTemperatureRate r,SoilTemperatureAuxiliary a,SoilTemperatureExogenous ex)
    {
        _NoSnowSoilSurfaceTemperature.CalculateModel(s,s1, r, a, ex);
        a.noSnowSoilSurfaceTemperature = s.soilSurfaceTemperature;
        _WithSnowSoilSurfaceTemperature.CalculateModel(s,s1, r, a, ex);
        _SoilLayerTemperature.CalculateModel(s,s1, r, a, ex);
    }

    /// <summary>
    /// initialization of the SoilTemperature component
    /// </summary>
    public void Init(SoilTemperatureState s,SoilTemperatureState s1,SoilTemperatureRate r,SoilTemperatureAuxiliary a,SoilTemperatureExogenous ex)
    {
        _SoilLayerTemperature.Init(s,s1, r, a, ex);
    }

    /// <summary>
    /// Initialization of SoilTemperature component
    /// </summary>
    public void Init(SoilTemperatureState s, SoilTemperatureState s1, SoilTemperatureRate r, SoilTemperatureAuxiliary a, SoilTemperatureExogenous ex)
    {
        _SoilLayerTemperature.Init(s, s1, r, a, ex);
    }

    /// <summary>
    /// constructor copy of SoilTemperature component
    /// </summary>
    /// <param name="toCopy"></param>
    public SoilTemperatureComponent(SoilTemperatureComponent toCopy): this() // copy constructor 
    {
        dampingFactor = toCopy.dampingFactor;
        timeStep = toCopy.timeStep;
        
        for (int i = 0; i < noOfSoilLayers; i++)
            { soilMoistureConst[i] = toCopy.soilMoistureConst[i]; }
    
        baseTemp = toCopy.baseTemp;
        initialSurfaceTemp = toCopy.initialSurfaceTemp;
        densityAir = toCopy.densityAir;
        specificHeatCapacityAir = toCopy.specificHeatCapacityAir;
        densityHumus = toCopy.densityHumus;
        specificHeatCapacityHumus = toCopy.specificHeatCapacityHumus;
        densityWater = toCopy.densityWater;
        specificHeatCapacityWater = toCopy.specificHeatCapacityWater;
        quartzRawDensity = toCopy.quartzRawDensity;
        specificHeatCapacityQuartz = toCopy.specificHeatCapacityQuartz;
        nTau = toCopy.nTau;
        noOfTempLayers = toCopy.noOfTempLayers;
        noOfTempLayersPlus1 = toCopy.noOfTempLayersPlus1;
        noOfSoilLayers = toCopy.noOfSoilLayers;
        
        for (int i = 0; i < noOfTempLayers; i++)
            { layerThickness[i] = toCopy.layerThickness[i]; }
    
        
        for (int i = 0; i < noOfSoilLayers; i++)
            { soilBulkDensity[i] = toCopy.soilBulkDensity[i]; }
    
        
        for (int i = 0; i < noOfSoilLayers; i++)
            { saturation[i] = toCopy.saturation[i]; }
    
        
        for (int i = 0; i < noOfSoilLayers; i++)
            { soilOrganicMatter[i] = toCopy.soilOrganicMatter[i]; }
    
}
}