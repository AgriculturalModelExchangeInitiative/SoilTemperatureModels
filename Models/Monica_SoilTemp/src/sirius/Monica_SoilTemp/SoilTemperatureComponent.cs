
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using CRA.ModelLayer.MetadataTypes;
using CRA.ModelLayer.Core;
using CRA.ModelLayer.Strategy;
using System.Reflection;
using VarInfo=CRA.ModelLayer.Core.VarInfo;
using Preconditions=CRA.ModelLayer.Core.Preconditions;
using CRA.AgroManagement;       

using SiriusQualitySoilTemperature.DomainClass;
namespace SiriusQualitySoilTemperature.Strategies
{
    public class SoilTemperatureComponent : IStrategySiriusQualitySoilTemperature
    {
        public SoilTemperatureComponent()
        {
            ModellingOptions mo0_0 = new ModellingOptions();
            //Parameters
            List<VarInfo> _parameters0_0 = new List<VarInfo>();
            VarInfo v1 = new CompositeStrategyVarInfo(_NoSnowSoilSurfaceTemperature, "dampingFactor");
            _parameters0_0.Add(v1);
            VarInfo v2 = new CompositeStrategyVarInfo(_SoilLayerTemperature, "timeStep");
            _parameters0_0.Add(v2);
            VarInfo v3 = new CompositeStrategyVarInfo(_SoilLayerTemperature, "soilMoistureConst");
            _parameters0_0.Add(v3);
            VarInfo v4 = new CompositeStrategyVarInfo(_SoilLayerTemperature, "baseTemp");
            _parameters0_0.Add(v4);
            VarInfo v5 = new CompositeStrategyVarInfo(_SoilLayerTemperature, "initialSurfaceTemp");
            _parameters0_0.Add(v5);
            VarInfo v6 = new CompositeStrategyVarInfo(_SoilLayerTemperature, "densityAir");
            _parameters0_0.Add(v6);
            VarInfo v7 = new CompositeStrategyVarInfo(_SoilLayerTemperature, "specificHeatCapacityAir");
            _parameters0_0.Add(v7);
            VarInfo v8 = new CompositeStrategyVarInfo(_SoilLayerTemperature, "densityHumus");
            _parameters0_0.Add(v8);
            VarInfo v9 = new CompositeStrategyVarInfo(_SoilLayerTemperature, "specificHeatCapacityHumus");
            _parameters0_0.Add(v9);
            VarInfo v10 = new CompositeStrategyVarInfo(_SoilLayerTemperature, "densityWater");
            _parameters0_0.Add(v10);
            VarInfo v11 = new CompositeStrategyVarInfo(_SoilLayerTemperature, "specificHeatCapacityWater");
            _parameters0_0.Add(v11);
            VarInfo v12 = new CompositeStrategyVarInfo(_SoilLayerTemperature, "quartzRawDensity");
            _parameters0_0.Add(v12);
            VarInfo v13 = new CompositeStrategyVarInfo(_SoilLayerTemperature, "specificHeatCapacityQuartz");
            _parameters0_0.Add(v13);
            VarInfo v14 = new CompositeStrategyVarInfo(_SoilLayerTemperature, "nTau");
            _parameters0_0.Add(v14);
            VarInfo v15 = new CompositeStrategyVarInfo(_SoilLayerTemperature, "noOfTempLayers");
            _parameters0_0.Add(v15);
            VarInfo v16 = new CompositeStrategyVarInfo(_SoilLayerTemperature, "noOfTempLayersPlus1");
            _parameters0_0.Add(v16);
            VarInfo v17 = new CompositeStrategyVarInfo(_SoilLayerTemperature, "noOfSoilLayers");
            _parameters0_0.Add(v17);
            VarInfo v18 = new CompositeStrategyVarInfo(_SoilLayerTemperature, "layerThickness");
            _parameters0_0.Add(v18);
            VarInfo v19 = new CompositeStrategyVarInfo(_SoilLayerTemperature, "soilBulkDensity");
            _parameters0_0.Add(v19);
            VarInfo v20 = new CompositeStrategyVarInfo(_SoilLayerTemperature, "saturation");
            _parameters0_0.Add(v20);
            VarInfo v21 = new CompositeStrategyVarInfo(_SoilLayerTemperature, "soilOrganicMatter");
            _parameters0_0.Add(v21);
            List<PropertyDescription> _inputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd1 = new PropertyDescription();
            pd1.DomainClassType = typeof(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureExogenous);
            pd1.PropertyName = "tmin";
            pd1.PropertyType = (SiriusQualitySoilTemperature.DomainClass.SoilTemperatureExogenousVarInfo.tmin).ValueType.TypeForCurrentValue;
            pd1.PropertyVarInfo =(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureExogenousVarInfo.tmin);
            _inputs0_0.Add(pd1);
            PropertyDescription pd2 = new PropertyDescription();
            pd2.DomainClassType = typeof(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureExogenous);
            pd2.PropertyName = "tmax";
            pd2.PropertyType = (SiriusQualitySoilTemperature.DomainClass.SoilTemperatureExogenousVarInfo.tmax).ValueType.TypeForCurrentValue;
            pd2.PropertyVarInfo =(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureExogenousVarInfo.tmax);
            _inputs0_0.Add(pd2);
            PropertyDescription pd3 = new PropertyDescription();
            pd3.DomainClassType = typeof(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureExogenous);
            pd3.PropertyName = "globrad";
            pd3.PropertyType = (SiriusQualitySoilTemperature.DomainClass.SoilTemperatureExogenousVarInfo.globrad).ValueType.TypeForCurrentValue;
            pd3.PropertyVarInfo =(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureExogenousVarInfo.globrad);
            _inputs0_0.Add(pd3);
            PropertyDescription pd4 = new PropertyDescription();
            pd4.DomainClassType = typeof(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureExogenous);
            pd4.PropertyName = "soilCoverage";
            pd4.PropertyType = (SiriusQualitySoilTemperature.DomainClass.SoilTemperatureExogenousVarInfo.soilCoverage).ValueType.TypeForCurrentValue;
            pd4.PropertyVarInfo =(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureExogenousVarInfo.soilCoverage);
            _inputs0_0.Add(pd4);
            PropertyDescription pd5 = new PropertyDescription();
            pd5.DomainClassType = typeof(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureState);
            pd5.PropertyName = "soilSurfaceTemperature";
            pd5.PropertyType = (SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.soilSurfaceTemperature).ValueType.TypeForCurrentValue;
            pd5.PropertyVarInfo =(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.soilSurfaceTemperature);
            _inputs0_0.Add(pd5);
            PropertyDescription pd6 = new PropertyDescription();
            pd6.DomainClassType = typeof(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureExogenous);
            pd6.PropertyName = "soilSurfaceTemperatureBelowSnow";
            pd6.PropertyType = (SiriusQualitySoilTemperature.DomainClass.SoilTemperatureExogenousVarInfo.soilSurfaceTemperatureBelowSnow).ValueType.TypeForCurrentValue;
            pd6.PropertyVarInfo =(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureExogenousVarInfo.soilSurfaceTemperatureBelowSnow);
            _inputs0_0.Add(pd6);
            PropertyDescription pd7 = new PropertyDescription();
            pd7.DomainClassType = typeof(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureExogenous);
            pd7.PropertyName = "hasSnowCover";
            pd7.PropertyType = (SiriusQualitySoilTemperature.DomainClass.SoilTemperatureExogenousVarInfo.hasSnowCover).ValueType.TypeForCurrentValue;
            pd7.PropertyVarInfo =(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureExogenousVarInfo.hasSnowCover);
            _inputs0_0.Add(pd7);
            PropertyDescription pd8 = new PropertyDescription();
            pd8.DomainClassType = typeof(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureState);
            pd8.PropertyName = "soilTemperature";
            pd8.PropertyType = (SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.soilTemperature).ValueType.TypeForCurrentValue;
            pd8.PropertyVarInfo =(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.soilTemperature);
            _inputs0_0.Add(pd8);
            PropertyDescription pd9 = new PropertyDescription();
            pd9.DomainClassType = typeof(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureState);
            pd9.PropertyName = "V";
            pd9.PropertyType = (SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.V).ValueType.TypeForCurrentValue;
            pd9.PropertyVarInfo =(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.V);
            _inputs0_0.Add(pd9);
            PropertyDescription pd10 = new PropertyDescription();
            pd10.DomainClassType = typeof(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureState);
            pd10.PropertyName = "B";
            pd10.PropertyType = (SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.B).ValueType.TypeForCurrentValue;
            pd10.PropertyVarInfo =(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.B);
            _inputs0_0.Add(pd10);
            PropertyDescription pd11 = new PropertyDescription();
            pd11.DomainClassType = typeof(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureState);
            pd11.PropertyName = "volumeMatrix";
            pd11.PropertyType = (SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.volumeMatrix).ValueType.TypeForCurrentValue;
            pd11.PropertyVarInfo =(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.volumeMatrix);
            _inputs0_0.Add(pd11);
            PropertyDescription pd12 = new PropertyDescription();
            pd12.DomainClassType = typeof(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureState);
            pd12.PropertyName = "volumeMatrixOld";
            pd12.PropertyType = (SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.volumeMatrixOld).ValueType.TypeForCurrentValue;
            pd12.PropertyVarInfo =(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.volumeMatrixOld);
            _inputs0_0.Add(pd12);
            PropertyDescription pd13 = new PropertyDescription();
            pd13.DomainClassType = typeof(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureState);
            pd13.PropertyName = "matrixPrimaryDiagonal";
            pd13.PropertyType = (SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.matrixPrimaryDiagonal).ValueType.TypeForCurrentValue;
            pd13.PropertyVarInfo =(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.matrixPrimaryDiagonal);
            _inputs0_0.Add(pd13);
            PropertyDescription pd14 = new PropertyDescription();
            pd14.DomainClassType = typeof(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureState);
            pd14.PropertyName = "matrixSecondaryDiagonal";
            pd14.PropertyType = (SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.matrixSecondaryDiagonal).ValueType.TypeForCurrentValue;
            pd14.PropertyVarInfo =(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.matrixSecondaryDiagonal);
            _inputs0_0.Add(pd14);
            PropertyDescription pd15 = new PropertyDescription();
            pd15.DomainClassType = typeof(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureState);
            pd15.PropertyName = "heatConductivity";
            pd15.PropertyType = (SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.heatConductivity).ValueType.TypeForCurrentValue;
            pd15.PropertyVarInfo =(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.heatConductivity);
            _inputs0_0.Add(pd15);
            PropertyDescription pd16 = new PropertyDescription();
            pd16.DomainClassType = typeof(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureState);
            pd16.PropertyName = "heatConductivityMean";
            pd16.PropertyType = (SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.heatConductivityMean).ValueType.TypeForCurrentValue;
            pd16.PropertyVarInfo =(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.heatConductivityMean);
            _inputs0_0.Add(pd16);
            PropertyDescription pd17 = new PropertyDescription();
            pd17.DomainClassType = typeof(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureState);
            pd17.PropertyName = "heatCapacity";
            pd17.PropertyType = (SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.heatCapacity).ValueType.TypeForCurrentValue;
            pd17.PropertyVarInfo =(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.heatCapacity);
            _inputs0_0.Add(pd17);
            mo0_0.Inputs=_inputs0_0;
            List<PropertyDescription> _outputs0_0 = new List<PropertyDescription>();
            PropertyDescription pd18 = new PropertyDescription();
            pd18.DomainClassType = typeof(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureState);
            pd18.PropertyName = "soilSurfaceTemperature";
            pd18.PropertyType = (SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.soilSurfaceTemperature).ValueType.TypeForCurrentValue;
            pd18.PropertyVarInfo =(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.soilSurfaceTemperature);
            _outputs0_0.Add(pd18);
            PropertyDescription pd19 = new PropertyDescription();
            pd19.DomainClassType = typeof(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureState);
            pd19.PropertyName = "soilTemperature";
            pd19.PropertyType = (SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.soilTemperature).ValueType.TypeForCurrentValue;
            pd19.PropertyVarInfo =(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.soilTemperature);
            _outputs0_0.Add(pd19);
            PropertyDescription pd20 = new PropertyDescription();
            pd20.DomainClassType = typeof(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureState);
            pd20.PropertyName = "V";
            pd20.PropertyType = (SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.V).ValueType.TypeForCurrentValue;
            pd20.PropertyVarInfo =(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.V);
            _outputs0_0.Add(pd20);
            PropertyDescription pd21 = new PropertyDescription();
            pd21.DomainClassType = typeof(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureState);
            pd21.PropertyName = "B";
            pd21.PropertyType = (SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.B).ValueType.TypeForCurrentValue;
            pd21.PropertyVarInfo =(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.B);
            _outputs0_0.Add(pd21);
            PropertyDescription pd22 = new PropertyDescription();
            pd22.DomainClassType = typeof(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureState);
            pd22.PropertyName = "volumeMatrix";
            pd22.PropertyType = (SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.volumeMatrix).ValueType.TypeForCurrentValue;
            pd22.PropertyVarInfo =(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.volumeMatrix);
            _outputs0_0.Add(pd22);
            PropertyDescription pd23 = new PropertyDescription();
            pd23.DomainClassType = typeof(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureState);
            pd23.PropertyName = "volumeMatrixOld";
            pd23.PropertyType = (SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.volumeMatrixOld).ValueType.TypeForCurrentValue;
            pd23.PropertyVarInfo =(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.volumeMatrixOld);
            _outputs0_0.Add(pd23);
            PropertyDescription pd24 = new PropertyDescription();
            pd24.DomainClassType = typeof(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureState);
            pd24.PropertyName = "matrixPrimaryDiagonal";
            pd24.PropertyType = (SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.matrixPrimaryDiagonal).ValueType.TypeForCurrentValue;
            pd24.PropertyVarInfo =(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.matrixPrimaryDiagonal);
            _outputs0_0.Add(pd24);
            PropertyDescription pd25 = new PropertyDescription();
            pd25.DomainClassType = typeof(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureState);
            pd25.PropertyName = "matrixSecondaryDiagonal";
            pd25.PropertyType = (SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.matrixSecondaryDiagonal).ValueType.TypeForCurrentValue;
            pd25.PropertyVarInfo =(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.matrixSecondaryDiagonal);
            _outputs0_0.Add(pd25);
            PropertyDescription pd26 = new PropertyDescription();
            pd26.DomainClassType = typeof(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureState);
            pd26.PropertyName = "heatConductivity";
            pd26.PropertyType = (SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.heatConductivity).ValueType.TypeForCurrentValue;
            pd26.PropertyVarInfo =(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.heatConductivity);
            _outputs0_0.Add(pd26);
            PropertyDescription pd27 = new PropertyDescription();
            pd27.DomainClassType = typeof(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureState);
            pd27.PropertyName = "heatConductivityMean";
            pd27.PropertyType = (SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.heatConductivityMean).ValueType.TypeForCurrentValue;
            pd27.PropertyVarInfo =(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.heatConductivityMean);
            _outputs0_0.Add(pd27);
            PropertyDescription pd28 = new PropertyDescription();
            pd28.DomainClassType = typeof(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureState);
            pd28.PropertyName = "heatCapacity";
            pd28.PropertyType = (SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.heatCapacity).ValueType.TypeForCurrentValue;
            pd28.PropertyVarInfo =(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.heatCapacity);
            _outputs0_0.Add(pd28);
            mo0_0.Outputs=_outputs0_0;
            List<string> lAssStrat0_0 = new List<string>();
            lAssStrat0_0.Add(typeof(SiriusQualitySoilTemperature.Strategies.NoSnowSoilSurfaceTemperature).FullName);
            lAssStrat0_0.Add(typeof(SiriusQualitySoilTemperature.Strategies.WithSnowSoilSurfaceTemperature).FullName);
            lAssStrat0_0.Add(typeof(SiriusQualitySoilTemperature.Strategies.SoilLayerTemperature).FullName);
            mo0_0.AssociatedStrategies = lAssStrat0_0;
            _modellingOptionsManager = new ModellingOptionsManager(mo0_0);
            SetStaticParametersVarInfoDefinitions();
            SetPublisherData();
        }

        public string Description
        {
            get { return "" ;}
        }

        public string URL
        {
            get { return "" ;}
        }

        public string Domain
        {
            get { return "";}
        }

        public string ModelType
        {
            get { return "";}
        }

        public bool IsContext
        {
            get { return false;}
        }

        public IList<int> TimeStep
        {
            get
            {
                IList<int> ts = new List<int>();
                return ts;
            }
        }

        private  PublisherData _pd;
        public PublisherData PublisherData
        {
            get { return _pd;} 
        }

        private  void SetPublisherData()
        {
            _pd = new CRA.ModelLayer.MetadataTypes.PublisherData();
            _pd.Add("Creator", "Michael Berg-Mohnicke");
            _pd.Add("Date", "");
            _pd.Add("Publisher", "ZALF e.V. "); 
        }

        private ModellingOptionsManager _modellingOptionsManager;
        public ModellingOptionsManager ModellingOptionsManager
        {
            get { return _modellingOptionsManager; } 
        }

        public IEnumerable<Type> GetStrategyDomainClassesTypes()
        {
            return new List<Type>() {  typeof(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureState), typeof(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureState), typeof(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureRate), typeof(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureAuxiliary), typeof(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureExogenous)};
        }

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

        public void SetParametersDefaultValue()
        {
            _modellingOptionsManager.SetParametersDefaultValue();
            _NoSnowSoilSurfaceTemperature.SetParametersDefaultValue();
            _WithSnowSoilSurfaceTemperature.SetParametersDefaultValue();
            _SoilLayerTemperature.SetParametersDefaultValue();
        }

        private static void SetStaticParametersVarInfoDefinitions()
        {

            dampingFactorVarInfo.Name = "dampingFactor";
            dampingFactorVarInfo.Description = "dampingFactor";
            dampingFactorVarInfo.MaxValue = -1D;
            dampingFactorVarInfo.MinValue = -1D;
            dampingFactorVarInfo.DefaultValue = 0.8;
            dampingFactorVarInfo.Units = "dimensionless";
            dampingFactorVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

            timeStepVarInfo.Name = "timeStep";
            timeStepVarInfo.Description = "timeStep";
            timeStepVarInfo.MaxValue = -1D;
            timeStepVarInfo.MinValue = -1D;
            timeStepVarInfo.DefaultValue = 1.0;
            timeStepVarInfo.Units = "dimensionless";
            timeStepVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

            soilMoistureConstVarInfo.Name = "soilMoistureConst";
            soilMoistureConstVarInfo.Description = "constant soilmoisture during the model run";
            soilMoistureConstVarInfo.MaxValue = -1D;
            soilMoistureConstVarInfo.MinValue = -1D;
            soilMoistureConstVarInfo.DefaultValue = -1D;
            soilMoistureConstVarInfo.Units = "m**3/m**3";
            soilMoistureConstVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("ArrayDouble");

            baseTempVarInfo.Name = "baseTemp";
            baseTempVarInfo.Description = "baseTemperature";
            baseTempVarInfo.MaxValue = -1D;
            baseTempVarInfo.MinValue = -1D;
            baseTempVarInfo.DefaultValue = 9.5;
            baseTempVarInfo.Units = "°C";
            baseTempVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

            initialSurfaceTempVarInfo.Name = "initialSurfaceTemp";
            initialSurfaceTempVarInfo.Description = "initialSurfaceTemperature";
            initialSurfaceTempVarInfo.MaxValue = -1D;
            initialSurfaceTempVarInfo.MinValue = -1D;
            initialSurfaceTempVarInfo.DefaultValue = 10.0;
            initialSurfaceTempVarInfo.Units = "°C";
            initialSurfaceTempVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

            densityAirVarInfo.Name = "densityAir";
            densityAirVarInfo.Description = "DensityAir";
            densityAirVarInfo.MaxValue = -1D;
            densityAirVarInfo.MinValue = -1D;
            densityAirVarInfo.DefaultValue = 1.25;
            densityAirVarInfo.Units = "kg/m**3";
            densityAirVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

            specificHeatCapacityAirVarInfo.Name = "specificHeatCapacityAir";
            specificHeatCapacityAirVarInfo.Description = "SpecificHeatCapacityAir";
            specificHeatCapacityAirVarInfo.MaxValue = -1D;
            specificHeatCapacityAirVarInfo.MinValue = -1D;
            specificHeatCapacityAirVarInfo.DefaultValue = 1005.0;
            specificHeatCapacityAirVarInfo.Units = "J/kg/K";
            specificHeatCapacityAirVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

            densityHumusVarInfo.Name = "densityHumus";
            densityHumusVarInfo.Description = "DensityHumus";
            densityHumusVarInfo.MaxValue = -1D;
            densityHumusVarInfo.MinValue = -1D;
            densityHumusVarInfo.DefaultValue = 1300.0;
            densityHumusVarInfo.Units = "kg/m**3";
            densityHumusVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

            specificHeatCapacityHumusVarInfo.Name = "specificHeatCapacityHumus";
            specificHeatCapacityHumusVarInfo.Description = "SpecificHeatCapacityHumus";
            specificHeatCapacityHumusVarInfo.MaxValue = -1D;
            specificHeatCapacityHumusVarInfo.MinValue = -1D;
            specificHeatCapacityHumusVarInfo.DefaultValue = 1920.0;
            specificHeatCapacityHumusVarInfo.Units = "J/kg/K";
            specificHeatCapacityHumusVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

            densityWaterVarInfo.Name = "densityWater";
            densityWaterVarInfo.Description = "DensityWater";
            densityWaterVarInfo.MaxValue = -1D;
            densityWaterVarInfo.MinValue = -1D;
            densityWaterVarInfo.DefaultValue = 1000.0;
            densityWaterVarInfo.Units = "kg/m**3";
            densityWaterVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

            specificHeatCapacityWaterVarInfo.Name = "specificHeatCapacityWater";
            specificHeatCapacityWaterVarInfo.Description = "SpecificHeatCapacityWater";
            specificHeatCapacityWaterVarInfo.MaxValue = -1D;
            specificHeatCapacityWaterVarInfo.MinValue = -1D;
            specificHeatCapacityWaterVarInfo.DefaultValue = 4192.0;
            specificHeatCapacityWaterVarInfo.Units = "J/kg/K";
            specificHeatCapacityWaterVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

            quartzRawDensityVarInfo.Name = "quartzRawDensity";
            quartzRawDensityVarInfo.Description = "QuartzRawDensity";
            quartzRawDensityVarInfo.MaxValue = -1D;
            quartzRawDensityVarInfo.MinValue = -1D;
            quartzRawDensityVarInfo.DefaultValue = 2650.0;
            quartzRawDensityVarInfo.Units = "kg/m**3";
            quartzRawDensityVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

            specificHeatCapacityQuartzVarInfo.Name = "specificHeatCapacityQuartz";
            specificHeatCapacityQuartzVarInfo.Description = "SpecificHeatCapacityQuartz";
            specificHeatCapacityQuartzVarInfo.MaxValue = -1D;
            specificHeatCapacityQuartzVarInfo.MinValue = -1D;
            specificHeatCapacityQuartzVarInfo.DefaultValue = 750.0;
            specificHeatCapacityQuartzVarInfo.Units = "J/kg/K";
            specificHeatCapacityQuartzVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

            nTauVarInfo.Name = "nTau";
            nTauVarInfo.Description = "NTau";
            nTauVarInfo.MaxValue = -1D;
            nTauVarInfo.MinValue = -1D;
            nTauVarInfo.DefaultValue = 0.65;
            nTauVarInfo.Units = "?";
            nTauVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Double");

            noOfTempLayersVarInfo.Name = "noOfTempLayers";
            noOfTempLayersVarInfo.Description = "noOfTempLayers=noOfSoilLayers+2";
            noOfTempLayersVarInfo.MaxValue = -1D;
            noOfTempLayersVarInfo.MinValue = -1D;
            noOfTempLayersVarInfo.DefaultValue = 22;
            noOfTempLayersVarInfo.Units = "dimensionless";
            noOfTempLayersVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Integer");

            noOfTempLayersPlus1VarInfo.Name = "noOfTempLayersPlus1";
            noOfTempLayersPlus1VarInfo.Description = "for matrixSecondaryDiagonal";
            noOfTempLayersPlus1VarInfo.MaxValue = -1D;
            noOfTempLayersPlus1VarInfo.MinValue = -1D;
            noOfTempLayersPlus1VarInfo.DefaultValue = 23;
            noOfTempLayersPlus1VarInfo.Units = "dimensionless";
            noOfTempLayersPlus1VarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Integer");

            noOfSoilLayersVarInfo.Name = "noOfSoilLayers";
            noOfSoilLayersVarInfo.Description = "noOfSoilLayers";
            noOfSoilLayersVarInfo.MaxValue = -1D;
            noOfSoilLayersVarInfo.MinValue = -1D;
            noOfSoilLayersVarInfo.DefaultValue = 20;
            noOfSoilLayersVarInfo.Units = "dimensionless";
            noOfSoilLayersVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("Integer");

            layerThicknessVarInfo.Name = "layerThickness";
            layerThicknessVarInfo.Description = "layerThickness; the ground and bottom layer (the last two) get 2 * the last soil layer's and 1 m";
            layerThicknessVarInfo.MaxValue = -1D;
            layerThicknessVarInfo.MinValue = -1D;
            layerThicknessVarInfo.DefaultValue = -1D;
            layerThicknessVarInfo.Units = "m";
            layerThicknessVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("ArrayDouble");

            soilBulkDensityVarInfo.Name = "soilBulkDensity";
            soilBulkDensityVarInfo.Description = "bulkDensity";
            soilBulkDensityVarInfo.MaxValue = -1D;
            soilBulkDensityVarInfo.MinValue = -1D;
            soilBulkDensityVarInfo.DefaultValue = -1D;
            soilBulkDensityVarInfo.Units = "kg/m**3";
            soilBulkDensityVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("ArrayDouble");

            saturationVarInfo.Name = "saturation";
            saturationVarInfo.Description = "saturation";
            saturationVarInfo.MaxValue = -1D;
            saturationVarInfo.MinValue = -1D;
            saturationVarInfo.DefaultValue = -1D;
            saturationVarInfo.Units = "m**3/m**3";
            saturationVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("ArrayDouble");

            soilOrganicMatterVarInfo.Name = "soilOrganicMatter";
            soilOrganicMatterVarInfo.Description = "soilOrganicMatter";
            soilOrganicMatterVarInfo.MaxValue = -1D;
            soilOrganicMatterVarInfo.MinValue = -1D;
            soilOrganicMatterVarInfo.DefaultValue = -1D;
            soilOrganicMatterVarInfo.Units = "m**3/m**3";
            soilOrganicMatterVarInfo.ValueType = VarInfoValueTypes.GetInstanceForName("ArrayDouble");
        }

        public static VarInfo dampingFactorVarInfo
        {
            get { return SiriusQualitySoilTemperature.Strategies.NoSnowSoilSurfaceTemperature.dampingFactorVarInfo;} 
        }

        public static VarInfo timeStepVarInfo
        {
            get { return SiriusQualitySoilTemperature.Strategies.SoilLayerTemperature.timeStepVarInfo;} 
        }

        public static VarInfo soilMoistureConstVarInfo
        {
            get { return SiriusQualitySoilTemperature.Strategies.SoilLayerTemperature.soilMoistureConstVarInfo;} 
        }

        public static VarInfo baseTempVarInfo
        {
            get { return SiriusQualitySoilTemperature.Strategies.SoilLayerTemperature.baseTempVarInfo;} 
        }

        public static VarInfo initialSurfaceTempVarInfo
        {
            get { return SiriusQualitySoilTemperature.Strategies.SoilLayerTemperature.initialSurfaceTempVarInfo;} 
        }

        public static VarInfo densityAirVarInfo
        {
            get { return SiriusQualitySoilTemperature.Strategies.SoilLayerTemperature.densityAirVarInfo;} 
        }

        public static VarInfo specificHeatCapacityAirVarInfo
        {
            get { return SiriusQualitySoilTemperature.Strategies.SoilLayerTemperature.specificHeatCapacityAirVarInfo;} 
        }

        public static VarInfo densityHumusVarInfo
        {
            get { return SiriusQualitySoilTemperature.Strategies.SoilLayerTemperature.densityHumusVarInfo;} 
        }

        public static VarInfo specificHeatCapacityHumusVarInfo
        {
            get { return SiriusQualitySoilTemperature.Strategies.SoilLayerTemperature.specificHeatCapacityHumusVarInfo;} 
        }

        public static VarInfo densityWaterVarInfo
        {
            get { return SiriusQualitySoilTemperature.Strategies.SoilLayerTemperature.densityWaterVarInfo;} 
        }

        public static VarInfo specificHeatCapacityWaterVarInfo
        {
            get { return SiriusQualitySoilTemperature.Strategies.SoilLayerTemperature.specificHeatCapacityWaterVarInfo;} 
        }

        public static VarInfo quartzRawDensityVarInfo
        {
            get { return SiriusQualitySoilTemperature.Strategies.SoilLayerTemperature.quartzRawDensityVarInfo;} 
        }

        public static VarInfo specificHeatCapacityQuartzVarInfo
        {
            get { return SiriusQualitySoilTemperature.Strategies.SoilLayerTemperature.specificHeatCapacityQuartzVarInfo;} 
        }

        public static VarInfo nTauVarInfo
        {
            get { return SiriusQualitySoilTemperature.Strategies.SoilLayerTemperature.nTauVarInfo;} 
        }

        public static VarInfo noOfTempLayersVarInfo
        {
            get { return SiriusQualitySoilTemperature.Strategies.SoilLayerTemperature.noOfTempLayersVarInfo;} 
        }

        public static VarInfo noOfTempLayersPlus1VarInfo
        {
            get { return SiriusQualitySoilTemperature.Strategies.SoilLayerTemperature.noOfTempLayersPlus1VarInfo;} 
        }

        public static VarInfo noOfSoilLayersVarInfo
        {
            get { return SiriusQualitySoilTemperature.Strategies.SoilLayerTemperature.noOfSoilLayersVarInfo;} 
        }

        public static VarInfo layerThicknessVarInfo
        {
            get { return SiriusQualitySoilTemperature.Strategies.SoilLayerTemperature.layerThicknessVarInfo;} 
        }

        public static VarInfo soilBulkDensityVarInfo
        {
            get { return SiriusQualitySoilTemperature.Strategies.SoilLayerTemperature.soilBulkDensityVarInfo;} 
        }

        public static VarInfo saturationVarInfo
        {
            get { return SiriusQualitySoilTemperature.Strategies.SoilLayerTemperature.saturationVarInfo;} 
        }

        public static VarInfo soilOrganicMatterVarInfo
        {
            get { return SiriusQualitySoilTemperature.Strategies.SoilLayerTemperature.soilOrganicMatterVarInfo;} 
        }

        public string TestPostConditions(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureState s,SiriusQualitySoilTemperature.DomainClass.SoilTemperatureState s1,SiriusQualitySoilTemperature.DomainClass.SoilTemperatureRate r,SiriusQualitySoilTemperature.DomainClass.SoilTemperatureAuxiliary a,SiriusQualitySoilTemperature.DomainClass.SoilTemperatureExogenous ex,string callID)
        {
            try
            {
                //Set current values of the outputs to the static VarInfo representing the output properties of the domain classes
                SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.soilSurfaceTemperature.CurrentValue=s.soilSurfaceTemperature;
                SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.soilTemperature.CurrentValue=s.soilTemperature;
                SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.V.CurrentValue=s.V;
                SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.B.CurrentValue=s.B;
                SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.volumeMatrix.CurrentValue=s.volumeMatrix;
                SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.volumeMatrixOld.CurrentValue=s.volumeMatrixOld;
                SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.matrixPrimaryDiagonal.CurrentValue=s.matrixPrimaryDiagonal;
                SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.matrixSecondaryDiagonal.CurrentValue=s.matrixSecondaryDiagonal;
                SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.heatConductivity.CurrentValue=s.heatConductivity;
                SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.heatConductivityMean.CurrentValue=s.heatConductivityMean;
                SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.heatCapacity.CurrentValue=s.heatCapacity;

                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 

                RangeBasedCondition r39 = new RangeBasedCondition(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.soilSurfaceTemperature);
                if(r39.ApplicableVarInfoValueTypes.Contains( SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.soilSurfaceTemperature.ValueType)){prc.AddCondition(r39);}
                RangeBasedCondition r40 = new RangeBasedCondition(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.soilTemperature);
                if(r40.ApplicableVarInfoValueTypes.Contains( SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.soilTemperature.ValueType)){prc.AddCondition(r40);}
                RangeBasedCondition r41 = new RangeBasedCondition(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.V);
                if(r41.ApplicableVarInfoValueTypes.Contains( SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.V.ValueType)){prc.AddCondition(r41);}
                RangeBasedCondition r42 = new RangeBasedCondition(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.B);
                if(r42.ApplicableVarInfoValueTypes.Contains( SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.B.ValueType)){prc.AddCondition(r42);}
                RangeBasedCondition r43 = new RangeBasedCondition(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.volumeMatrix);
                if(r43.ApplicableVarInfoValueTypes.Contains( SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.volumeMatrix.ValueType)){prc.AddCondition(r43);}
                RangeBasedCondition r44 = new RangeBasedCondition(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.volumeMatrixOld);
                if(r44.ApplicableVarInfoValueTypes.Contains( SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.volumeMatrixOld.ValueType)){prc.AddCondition(r44);}
                RangeBasedCondition r45 = new RangeBasedCondition(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.matrixPrimaryDiagonal);
                if(r45.ApplicableVarInfoValueTypes.Contains( SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.matrixPrimaryDiagonal.ValueType)){prc.AddCondition(r45);}
                RangeBasedCondition r46 = new RangeBasedCondition(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.matrixSecondaryDiagonal);
                if(r46.ApplicableVarInfoValueTypes.Contains( SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.matrixSecondaryDiagonal.ValueType)){prc.AddCondition(r46);}
                RangeBasedCondition r47 = new RangeBasedCondition(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.heatConductivity);
                if(r47.ApplicableVarInfoValueTypes.Contains( SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.heatConductivity.ValueType)){prc.AddCondition(r47);}
                RangeBasedCondition r48 = new RangeBasedCondition(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.heatConductivityMean);
                if(r48.ApplicableVarInfoValueTypes.Contains( SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.heatConductivityMean.ValueType)){prc.AddCondition(r48);}
                RangeBasedCondition r49 = new RangeBasedCondition(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.heatCapacity);
                if(r49.ApplicableVarInfoValueTypes.Contains( SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.heatCapacity.ValueType)){prc.AddCondition(r49);}

                string ret = "";
                ret += _NoSnowSoilSurfaceTemperature.TestPostConditions(s, s1, r, a, ex, " strategy SiriusQualitySoilTemperature.Strategies.SoilTemperature");
                ret += _WithSnowSoilSurfaceTemperature.TestPostConditions(s, s1, r, a, ex, " strategy SiriusQualitySoilTemperature.Strategies.SoilTemperature");
                ret += _SoilLayerTemperature.TestPostConditions(s, s1, r, a, ex, " strategy SiriusQualitySoilTemperature.Strategies.SoilTemperature");
                if (ret != "") { pre.TestsOut(ret, true, "   postconditions tests of associated classes"); }

                string postConditionsResult = pre.VerifyPostconditions(prc, callID); if (!string.IsNullOrEmpty(postConditionsResult)) { pre.TestsOut(postConditionsResult, true, "PostConditions errors in strategy " + this.GetType().Name); } return postConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = "Component SiriusQuality.SoilTemperature, " + this.GetType().Name + ": Unhandled exception running post-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public string TestPreConditions(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureState s,SiriusQualitySoilTemperature.DomainClass.SoilTemperatureState s1,SiriusQualitySoilTemperature.DomainClass.SoilTemperatureRate r,SiriusQualitySoilTemperature.DomainClass.SoilTemperatureAuxiliary a,SiriusQualitySoilTemperature.DomainClass.SoilTemperatureExogenous ex,string callID)
        {
            try
            {
                //Set current values of the inputs to the static VarInfo representing the inputs properties of the domain classes
                SiriusQualitySoilTemperature.DomainClass.SoilTemperatureExogenousVarInfo.tmin.CurrentValue=ex.tmin;
                SiriusQualitySoilTemperature.DomainClass.SoilTemperatureExogenousVarInfo.tmax.CurrentValue=ex.tmax;
                SiriusQualitySoilTemperature.DomainClass.SoilTemperatureExogenousVarInfo.globrad.CurrentValue=ex.globrad;
                SiriusQualitySoilTemperature.DomainClass.SoilTemperatureExogenousVarInfo.soilCoverage.CurrentValue=ex.soilCoverage;
                SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.soilSurfaceTemperature.CurrentValue=s.soilSurfaceTemperature;
                SiriusQualitySoilTemperature.DomainClass.SoilTemperatureExogenousVarInfo.soilSurfaceTemperatureBelowSnow.CurrentValue=ex.soilSurfaceTemperatureBelowSnow;
                SiriusQualitySoilTemperature.DomainClass.SoilTemperatureExogenousVarInfo.hasSnowCover.CurrentValue=ex.hasSnowCover;
                SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.soilTemperature.CurrentValue=s.soilTemperature;
                SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.V.CurrentValue=s.V;
                SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.B.CurrentValue=s.B;
                SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.volumeMatrix.CurrentValue=s.volumeMatrix;
                SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.volumeMatrixOld.CurrentValue=s.volumeMatrixOld;
                SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.matrixPrimaryDiagonal.CurrentValue=s.matrixPrimaryDiagonal;
                SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.matrixSecondaryDiagonal.CurrentValue=s.matrixSecondaryDiagonal;
                SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.heatConductivity.CurrentValue=s.heatConductivity;
                SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.heatConductivityMean.CurrentValue=s.heatConductivityMean;
                SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.heatCapacity.CurrentValue=s.heatCapacity;
                ConditionsCollection prc = new ConditionsCollection();
                Preconditions pre = new Preconditions(); 
                RangeBasedCondition r1 = new RangeBasedCondition(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureExogenousVarInfo.tmin);
                if(r1.ApplicableVarInfoValueTypes.Contains( SiriusQualitySoilTemperature.DomainClass.SoilTemperatureExogenousVarInfo.tmin.ValueType)){prc.AddCondition(r1);}
                RangeBasedCondition r2 = new RangeBasedCondition(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureExogenousVarInfo.tmax);
                if(r2.ApplicableVarInfoValueTypes.Contains( SiriusQualitySoilTemperature.DomainClass.SoilTemperatureExogenousVarInfo.tmax.ValueType)){prc.AddCondition(r2);}
                RangeBasedCondition r3 = new RangeBasedCondition(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureExogenousVarInfo.globrad);
                if(r3.ApplicableVarInfoValueTypes.Contains( SiriusQualitySoilTemperature.DomainClass.SoilTemperatureExogenousVarInfo.globrad.ValueType)){prc.AddCondition(r3);}
                RangeBasedCondition r4 = new RangeBasedCondition(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureExogenousVarInfo.soilCoverage);
                if(r4.ApplicableVarInfoValueTypes.Contains( SiriusQualitySoilTemperature.DomainClass.SoilTemperatureExogenousVarInfo.soilCoverage.ValueType)){prc.AddCondition(r4);}
                RangeBasedCondition r5 = new RangeBasedCondition(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.soilSurfaceTemperature);
                if(r5.ApplicableVarInfoValueTypes.Contains( SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.soilSurfaceTemperature.ValueType)){prc.AddCondition(r5);}
                RangeBasedCondition r6 = new RangeBasedCondition(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureExogenousVarInfo.soilSurfaceTemperatureBelowSnow);
                if(r6.ApplicableVarInfoValueTypes.Contains( SiriusQualitySoilTemperature.DomainClass.SoilTemperatureExogenousVarInfo.soilSurfaceTemperatureBelowSnow.ValueType)){prc.AddCondition(r6);}
                RangeBasedCondition r7 = new RangeBasedCondition(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureExogenousVarInfo.hasSnowCover);
                if(r7.ApplicableVarInfoValueTypes.Contains( SiriusQualitySoilTemperature.DomainClass.SoilTemperatureExogenousVarInfo.hasSnowCover.ValueType)){prc.AddCondition(r7);}
                RangeBasedCondition r8 = new RangeBasedCondition(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.soilTemperature);
                if(r8.ApplicableVarInfoValueTypes.Contains( SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.soilTemperature.ValueType)){prc.AddCondition(r8);}
                RangeBasedCondition r9 = new RangeBasedCondition(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.V);
                if(r9.ApplicableVarInfoValueTypes.Contains( SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.V.ValueType)){prc.AddCondition(r9);}
                RangeBasedCondition r10 = new RangeBasedCondition(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.B);
                if(r10.ApplicableVarInfoValueTypes.Contains( SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.B.ValueType)){prc.AddCondition(r10);}
                RangeBasedCondition r11 = new RangeBasedCondition(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.volumeMatrix);
                if(r11.ApplicableVarInfoValueTypes.Contains( SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.volumeMatrix.ValueType)){prc.AddCondition(r11);}
                RangeBasedCondition r12 = new RangeBasedCondition(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.volumeMatrixOld);
                if(r12.ApplicableVarInfoValueTypes.Contains( SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.volumeMatrixOld.ValueType)){prc.AddCondition(r12);}
                RangeBasedCondition r13 = new RangeBasedCondition(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.matrixPrimaryDiagonal);
                if(r13.ApplicableVarInfoValueTypes.Contains( SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.matrixPrimaryDiagonal.ValueType)){prc.AddCondition(r13);}
                RangeBasedCondition r14 = new RangeBasedCondition(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.matrixSecondaryDiagonal);
                if(r14.ApplicableVarInfoValueTypes.Contains( SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.matrixSecondaryDiagonal.ValueType)){prc.AddCondition(r14);}
                RangeBasedCondition r15 = new RangeBasedCondition(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.heatConductivity);
                if(r15.ApplicableVarInfoValueTypes.Contains( SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.heatConductivity.ValueType)){prc.AddCondition(r15);}
                RangeBasedCondition r16 = new RangeBasedCondition(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.heatConductivityMean);
                if(r16.ApplicableVarInfoValueTypes.Contains( SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.heatConductivityMean.ValueType)){prc.AddCondition(r16);}
                RangeBasedCondition r17 = new RangeBasedCondition(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.heatCapacity);
                if(r17.ApplicableVarInfoValueTypes.Contains( SiriusQualitySoilTemperature.DomainClass.SoilTemperatureStateVarInfo.heatCapacity.ValueType)){prc.AddCondition(r17);}

                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("dampingFactor")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("timeStep")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("soilMoistureConst")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("baseTemp")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("initialSurfaceTemp")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("densityAir")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("specificHeatCapacityAir")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("densityHumus")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("specificHeatCapacityHumus")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("densityWater")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("specificHeatCapacityWater")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("quartzRawDensity")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("specificHeatCapacityQuartz")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("nTau")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("noOfTempLayers")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("noOfTempLayersPlus1")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("noOfSoilLayers")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("layerThickness")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("soilBulkDensity")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("saturation")));
                prc.AddCondition(new RangeBasedCondition(_modellingOptionsManager.GetParameterByName("soilOrganicMatter")));
                string ret = "";
                ret += _NoSnowSoilSurfaceTemperature.TestPreConditions(s, s1, r, a, ex, " strategy SiriusQualitySoilTemperature.Strategies.SoilTemperature");
                ret += _WithSnowSoilSurfaceTemperature.TestPreConditions(s, s1, r, a, ex, " strategy SiriusQualitySoilTemperature.Strategies.SoilTemperature");
                ret += _SoilLayerTemperature.TestPreConditions(s, s1, r, a, ex, " strategy SiriusQualitySoilTemperature.Strategies.SoilTemperature");
                if (ret != "") { pre.TestsOut(ret, true, "   preconditions tests of associated classes"); }

                string preConditionsResult = pre.VerifyPreconditions(prc, callID); if (!string.IsNullOrEmpty(preConditionsResult)) { pre.TestsOut(preConditionsResult, true, "PreConditions errors in component " + this.GetType().Name); } return preConditionsResult;
            }
            catch (Exception exception)
            {
                string msg = "Component SiriusQuality.SoilTemperature, " + this.GetType().Name + ": Unhandled exception running pre-condition test. ";
                throw new Exception(msg, exception);
            }
        }

        public void Estimate(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureState s,SiriusQualitySoilTemperature.DomainClass.SoilTemperatureState s1,SiriusQualitySoilTemperature.DomainClass.SoilTemperatureRate r,SiriusQualitySoilTemperature.DomainClass.SoilTemperatureAuxiliary a,SiriusQualitySoilTemperature.DomainClass.SoilTemperatureExogenous ex)
        {
            try
            {
                CalculateModel(s, s1, r, a, ex);
            }
            catch (Exception exception)
            {
                string msg = "Error in component SiriusQualitySoilTemperature, strategy: " + this.GetType().Name + ": Unhandled exception running model. "+exception.GetType().FullName+" - "+exception.Message;
                throw new Exception(msg, exception);
            }
        }

        private void CalculateModel(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureState s,SiriusQualitySoilTemperature.DomainClass.SoilTemperatureState s1,SiriusQualitySoilTemperature.DomainClass.SoilTemperatureRate r,SiriusQualitySoilTemperature.DomainClass.SoilTemperatureAuxiliary a,SiriusQualitySoilTemperature.DomainClass.SoilTemperatureExogenous ex)
        {
            EstimateOfAssociatedClasses(s, s1, r, a, ex);
        }

        //Declaration of the associated strategies
        NoSnowSoilSurfaceTemperature _NoSnowSoilSurfaceTemperature = new NoSnowSoilSurfaceTemperature();
        WithSnowSoilSurfaceTemperature _WithSnowSoilSurfaceTemperature = new WithSnowSoilSurfaceTemperature();
        SoilLayerTemperature _SoilLayerTemperature = new SoilLayerTemperature();

        private void EstimateOfAssociatedClasses(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureState s,SiriusQualitySoilTemperature.DomainClass.SoilTemperatureState s1,SiriusQualitySoilTemperature.DomainClass.SoilTemperatureRate r,SiriusQualitySoilTemperature.DomainClass.SoilTemperatureAuxiliary a,SiriusQualitySoilTemperature.DomainClass.SoilTemperatureExogenous ex)
        {
            _NoSnowSoilSurfaceTemperature.Estimate(s,s1, r, a, ex);
            a.noSnowSoilSurfaceTemperature = s.soilSurfaceTemperature;
            _WithSnowSoilSurfaceTemperature.Estimate(s,s1, r, a, ex);
            _SoilLayerTemperature.Estimate(s,s1, r, a, ex);
        }

        public void Init(SiriusQualitySoilTemperature.DomainClass.SoilTemperatureState s,SiriusQualitySoilTemperature.DomainClass.SoilTemperatureState s1,SiriusQualitySoilTemperature.DomainClass.SoilTemperatureRate r,SiriusQualitySoilTemperature.DomainClass.SoilTemperatureAuxiliary a,SiriusQualitySoilTemperature.DomainClass.SoilTemperatureExogenous ex)
        {
            Tuple.Create(s.soilSurfaceTemperature, s.soilTemperature, s.V, s.B, s.volumeMatrix, s.volumeMatrixOld, s.matrixPrimaryDiagonal, s.matrixSecondaryDiagonal, s.heatConductivity, s.heatConductivityMean, s.heatCapacity) = init_soillayertemperature(noOfSoilLayers, noOfTempLayers, noOfTempLayersPlus1, timeStep, soilMoistureConst, baseTemp, initialSurfaceTemp, densityAir, specificHeatCapacityAir, densityHumus, specificHeatCapacityHumus, densityWater, specificHeatCapacityWater, quartzRawDensity, specificHeatCapacityQuartz, nTau, layerThickness, soilBulkDensity, saturation, soilOrganicMatter);
        }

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
    }