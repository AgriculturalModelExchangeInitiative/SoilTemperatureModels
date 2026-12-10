using System;
using System.Collections.Generic;
using System.Linq;
using SQCrop2ML_SoilTemperature.DomainClass;
using SQCrop2ML_SoilTemperature.Strategies;

namespace SiriusModel.Model.SoilTemperature
{
    class SoilTemperatureWrapper :  UniverseLink
    {
        private SoilTemperatureState s;
        private SoilTemperatureState s1;
        private SoilTemperatureRate r;
        private SoilTemperatureAuxiliary a;
        private SoilTemperatureExogenous ex;
        private SoilTemperatureComponent soiltemperatureComponent;

        public SoilTemperatureWrapper(Universe universe) : base(universe)
        {
            s = new SoilTemperatureState();
            r = new SoilTemperatureRate();
            a = new SoilTemperatureAuxiliary();
            ex = new SoilTemperatureExogenous();
            soiltemperatureComponent = new SoilTemperature();
            loadParameters();
        }

        public double soilSurfaceTemperature{ get { return s.soilSurfaceTemperature;}} 
     
        public double[] soilTemperature{ get { return s.soilTemperature;}} 
     
        public double[] V{ get { return s.V;}} 
     
        public double[] B{ get { return s.B;}} 
     
        public double[] volumeMatrix{ get { return s.volumeMatrix;}} 
     
        public double[] volumeMatrixOld{ get { return s.volumeMatrixOld;}} 
     
        public double[] matrixPrimaryDiagonal{ get { return s.matrixPrimaryDiagonal;}} 
     
        public double[] matrixSecondaryDiagonal{ get { return s.matrixSecondaryDiagonal;}} 
     
        public double[] heatConductivity{ get { return s.heatConductivity;}} 
     
        public double[] heatConductivityMean{ get { return s.heatConductivityMean;}} 
     
        public double[] heatCapacity{ get { return s.heatCapacity;}} 
     

        public SoilTemperatureWrapper(Universe universe, SoilTemperatureWrapper toCopy, bool copyAll) : base(universe)
        {
            s = (toCopy.s != null) ? new SoilTemperatureState(toCopy.s, copyAll) : null;
            r = (toCopy.r != null) ? new SoilTemperatureRate(toCopy.r, copyAll) : null;
            a = (toCopy.a != null) ? new SoilTemperatureAuxiliary(toCopy.a, copyAll) : null;
            ex = (toCopy.ex != null) ? new SoilTemperatureExogenous(toCopy.ex, copyAll) : null;
            if (copyAll)
            {
                soiltemperatureComponent = (toCopy.soiltemperatureComponent != null) ? new SoilTemperature(toCopy.soiltemperatureComponent) : null;
            }
        }

        public void Init(){
            setExogenous();
            loadParameters();
            soiltemperatureComponent.Init(s, s1, r, a, ex);
        }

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

        public void EstimateSoilTemperature(double noSnowSoilSurfaceTemperature, double tmin, double tmax, double globrad, double soilCoverage, double soilSurfaceTemperatureBelowSnow, bool hasSnowCover)
        {
            a.noSnowSoilSurfaceTemperature = noSnowSoilSurfaceTemperature;
            ex.tmin = tmin;
            ex.tmax = tmax;
            ex.globrad = globrad;
            ex.soilCoverage = soilCoverage;
            ex.soilSurfaceTemperatureBelowSnow = soilSurfaceTemperatureBelowSnow;
            ex.hasSnowCover = hasSnowCover;
            soiltemperatureComponent.CalculateModel(s,s1, r, a, ex);
        }

    }

}