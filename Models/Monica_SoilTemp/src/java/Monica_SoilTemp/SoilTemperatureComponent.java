public class SoilTemperatureComponent
{
    
    public SoilTemperatureComponent() { }

    NoSnowSoilSurfaceTemperature _NoSnowSoilSurfaceTemperature = new NoSnowSoilSurfaceTemperature();
    WithSnowSoilSurfaceTemperature _WithSnowSoilSurfaceTemperature = new WithSnowSoilSurfaceTemperature();
    SoilLayerTemperature _SoilLayerTemperature = new SoilLayerTemperature();

    public double getdampingFactor()
    { return _NoSnowSoilSurfaceTemperature.getdampingFactor(); }
    public void setdampingFactor(double _dampingFactor){
    _NoSnowSoilSurfaceTemperature.setdampingFactor(_dampingFactor);
    }

    public double gettimeStep()
    { return _SoilLayerTemperature.gettimeStep(); }
    public void settimeStep(double _timeStep){
    _SoilLayerTemperature.settimeStep(_timeStep);
    }

    public Double [] getsoilMoistureConst()
    { return _SoilLayerTemperature.getsoilMoistureConst(); }
    public void setsoilMoistureConst(Double [] _soilMoistureConst){
    _SoilLayerTemperature.setsoilMoistureConst(_soilMoistureConst);
    }

    public double getbaseTemp()
    { return _SoilLayerTemperature.getbaseTemp(); }
    public void setbaseTemp(double _baseTemp){
    _SoilLayerTemperature.setbaseTemp(_baseTemp);
    }

    public double getinitialSurfaceTemp()
    { return _SoilLayerTemperature.getinitialSurfaceTemp(); }
    public void setinitialSurfaceTemp(double _initialSurfaceTemp){
    _SoilLayerTemperature.setinitialSurfaceTemp(_initialSurfaceTemp);
    }

    public double getdensityAir()
    { return _SoilLayerTemperature.getdensityAir(); }
    public void setdensityAir(double _densityAir){
    _SoilLayerTemperature.setdensityAir(_densityAir);
    }

    public double getspecificHeatCapacityAir()
    { return _SoilLayerTemperature.getspecificHeatCapacityAir(); }
    public void setspecificHeatCapacityAir(double _specificHeatCapacityAir){
    _SoilLayerTemperature.setspecificHeatCapacityAir(_specificHeatCapacityAir);
    }

    public double getdensityHumus()
    { return _SoilLayerTemperature.getdensityHumus(); }
    public void setdensityHumus(double _densityHumus){
    _SoilLayerTemperature.setdensityHumus(_densityHumus);
    }

    public double getspecificHeatCapacityHumus()
    { return _SoilLayerTemperature.getspecificHeatCapacityHumus(); }
    public void setspecificHeatCapacityHumus(double _specificHeatCapacityHumus){
    _SoilLayerTemperature.setspecificHeatCapacityHumus(_specificHeatCapacityHumus);
    }

    public double getdensityWater()
    { return _SoilLayerTemperature.getdensityWater(); }
    public void setdensityWater(double _densityWater){
    _SoilLayerTemperature.setdensityWater(_densityWater);
    }

    public double getspecificHeatCapacityWater()
    { return _SoilLayerTemperature.getspecificHeatCapacityWater(); }
    public void setspecificHeatCapacityWater(double _specificHeatCapacityWater){
    _SoilLayerTemperature.setspecificHeatCapacityWater(_specificHeatCapacityWater);
    }

    public double getquartzRawDensity()
    { return _SoilLayerTemperature.getquartzRawDensity(); }
    public void setquartzRawDensity(double _quartzRawDensity){
    _SoilLayerTemperature.setquartzRawDensity(_quartzRawDensity);
    }

    public double getspecificHeatCapacityQuartz()
    { return _SoilLayerTemperature.getspecificHeatCapacityQuartz(); }
    public void setspecificHeatCapacityQuartz(double _specificHeatCapacityQuartz){
    _SoilLayerTemperature.setspecificHeatCapacityQuartz(_specificHeatCapacityQuartz);
    }

    public double getnTau()
    { return _SoilLayerTemperature.getnTau(); }
    public void setnTau(double _nTau){
    _SoilLayerTemperature.setnTau(_nTau);
    }

    public Integer getnoOfTempLayers()
    { return _SoilLayerTemperature.getnoOfTempLayers(); }
    public void setnoOfTempLayers(Integer _noOfTempLayers){
    _SoilLayerTemperature.setnoOfTempLayers(_noOfTempLayers);
    }

    public Integer getnoOfTempLayersPlus1()
    { return _SoilLayerTemperature.getnoOfTempLayersPlus1(); }
    public void setnoOfTempLayersPlus1(Integer _noOfTempLayersPlus1){
    _SoilLayerTemperature.setnoOfTempLayersPlus1(_noOfTempLayersPlus1);
    }

    public Integer getnoOfSoilLayers()
    { return _SoilLayerTemperature.getnoOfSoilLayers(); }
    public void setnoOfSoilLayers(Integer _noOfSoilLayers){
    _SoilLayerTemperature.setnoOfSoilLayers(_noOfSoilLayers);
    }

    public Double [] getlayerThickness()
    { return _SoilLayerTemperature.getlayerThickness(); }
    public void setlayerThickness(Double [] _layerThickness){
    _SoilLayerTemperature.setlayerThickness(_layerThickness);
    }

    public Double [] getsoilBulkDensity()
    { return _SoilLayerTemperature.getsoilBulkDensity(); }
    public void setsoilBulkDensity(Double [] _soilBulkDensity){
    _SoilLayerTemperature.setsoilBulkDensity(_soilBulkDensity);
    }

    public Double [] getsaturation()
    { return _SoilLayerTemperature.getsaturation(); }
    public void setsaturation(Double [] _saturation){
    _SoilLayerTemperature.setsaturation(_saturation);
    }

    public Double [] getsoilOrganicMatter()
    { return _SoilLayerTemperature.getsoilOrganicMatter(); }
    public void setsoilOrganicMatter(Double [] _soilOrganicMatter){
    _SoilLayerTemperature.setsoilOrganicMatter(_soilOrganicMatter);
    }
    public void  Calculate_Model(SoilTemperatureState s, SoilTemperatureState s1, SoilTemperatureRate r, SoilTemperatureAuxiliary a, SoilTemperatureExogenous ex)
    {
        _NoSnowSoilSurfaceTemperature.Calculate_Model(s, s1, r, a, ex);
        a.setnoSnowSoilSurfaceTemperature(s.getsoilSurfaceTemperature());
        _WithSnowSoilSurfaceTemperature.Calculate_Model(s, s1, r, a, ex);
        _SoilLayerTemperature.Calculate_Model(s, s1, r, a, ex);
    }
    private double dampingFactor;
    private double timeStep;
    private Double [] soilMoistureConst;
    private double baseTemp;
    private double initialSurfaceTemp;
    private double densityAir;
    private double specificHeatCapacityAir;
    private double densityHumus;
    private double specificHeatCapacityHumus;
    private double densityWater;
    private double specificHeatCapacityWater;
    private double quartzRawDensity;
    private double specificHeatCapacityQuartz;
    private double nTau;
    private Integer noOfTempLayers;
    private Integer noOfTempLayersPlus1;
    private Integer noOfSoilLayers;
    private Double [] layerThickness;
    private Double [] soilBulkDensity;
    private Double [] saturation;
    private Double [] soilOrganicMatter;
    public SoilTemperatureComponent(SoilTemperatureComponent toCopy) // copy constructor 
    {
        this.dampingFactor = toCopy.getdampingFactor();
        this.timeStep = toCopy.gettimeStep();
        
        for (int i = 0; i < toCopy.getsoilMoistureConst().length; i++)
        {
            soilMoistureConst[i] = toCopy.getsoilMoistureConst()[i];
        }
        this.baseTemp = toCopy.getbaseTemp();
        this.initialSurfaceTemp = toCopy.getinitialSurfaceTemp();
        this.densityAir = toCopy.getdensityAir();
        this.specificHeatCapacityAir = toCopy.getspecificHeatCapacityAir();
        this.densityHumus = toCopy.getdensityHumus();
        this.specificHeatCapacityHumus = toCopy.getspecificHeatCapacityHumus();
        this.densityWater = toCopy.getdensityWater();
        this.specificHeatCapacityWater = toCopy.getspecificHeatCapacityWater();
        this.quartzRawDensity = toCopy.getquartzRawDensity();
        this.specificHeatCapacityQuartz = toCopy.getspecificHeatCapacityQuartz();
        this.nTau = toCopy.getnTau();
        this.noOfTempLayers = toCopy.getnoOfTempLayers();
        this.noOfTempLayersPlus1 = toCopy.getnoOfTempLayersPlus1();
        this.noOfSoilLayers = toCopy.getnoOfSoilLayers();
        
        for (int i = 0; i < toCopy.getlayerThickness().length; i++)
        {
            layerThickness[i] = toCopy.getlayerThickness()[i];
        }
        
        for (int i = 0; i < toCopy.getsoilBulkDensity().length; i++)
        {
            soilBulkDensity[i] = toCopy.getsoilBulkDensity()[i];
        }
        
        for (int i = 0; i < toCopy.getsaturation().length; i++)
        {
            saturation[i] = toCopy.getsaturation()[i];
        }
        
        for (int i = 0; i < toCopy.getsoilOrganicMatter().length; i++)
        {
            soilOrganicMatter[i] = toCopy.getsoilOrganicMatter()[i];
        }

    }
    

    

    public void Init(SoilTemperatureState s, SoilTemperatureState s1, SoilTemperatureRate r, SoilTemperatureAuxiliary a, SoilTemperatureExogenous ex)
    {
        _SoilLayerTemperature.Init(s, s1, r, a, ex);
    }
    
}