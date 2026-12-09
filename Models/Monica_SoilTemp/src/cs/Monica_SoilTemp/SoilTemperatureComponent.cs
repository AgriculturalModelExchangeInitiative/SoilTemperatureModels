public class SoilTemperatureComponent
{
    
    /// <summary>
    /// Constructor of the SoilTemperatureComponent component")
    /// </summary>  
    public SoilTemperatureComponent() { }
    

    //Declaration of the associated strategies
    NoSnowSoilSurfaceTemperature _NoSnowSoilSurfaceTemperature = new NoSnowSoilSurfaceTemperature();
    WithSnowSoilSurfaceTemperature _WithSnowSoilSurfaceTemperature = new WithSnowSoilSurfaceTemperature();
    SoilLayerTemperature _SoilLayerTemperature = new SoilLayerTemperature();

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

    public void  CalculateModel(SoilTemperatureState s, SoilTemperatureState s1, SoilTemperatureRate r, SoilTemperatureAuxiliary a, SoilTemperatureExogenous ex)
    {
        _NoSnowSoilSurfaceTemperature.CalculateModel(s,s1, r, a, ex);
        a.noSnowSoilSurfaceTemperature = s.soilSurfaceTemperature;
        _WithSnowSoilSurfaceTemperature.CalculateModel(s,s1, r, a, ex);
        _SoilLayerTemperature.CalculateModel(s,s1, r, a, ex);
    }
    
    public SoilTemperatureComponent(SoilTemperatureComponent toCopy): this() // copy constructor 
    {

        dampingFactor = toCopy.dampingFactor;
        timeStep = toCopy.timeStep;
        
        for (int i = 0; i < 100; i++)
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
        
        for (int i = 0; i < 100; i++)
            { layerThickness[i] = toCopy.layerThickness[i]; }
    
        
        for (int i = 0; i < 100; i++)
            { soilBulkDensity[i] = toCopy.soilBulkDensity[i]; }
    
        
        for (int i = 0; i < 100; i++)
            { saturation[i] = toCopy.saturation[i]; }
    
        
        for (int i = 0; i < 100; i++)
            { soilOrganicMatter[i] = toCopy.soilOrganicMatter[i]; }
    
    }
    

    

    /// <summary>
    /// Initialization of SoilTemperature component
    /// </summary>

    public void Init(SoilTemperatureState s, SoilTemperatureState s1, SoilTemperatureRate r, SoilTemperatureAuxiliary a, SoilTemperatureExogenous ex)
    {
        _SoilLayerTemperature.Init(s,s1, r, a, ex);
    }
    
}