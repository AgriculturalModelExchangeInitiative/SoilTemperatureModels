// @@tagdynamic@@
// @@tagdepends: vle.discrete-time @@endtagdepends

#include <vle/DiscreteTime.hpp>
namespace vd = vle::devs;
namespace vv = vle::value;
// Definition du namespace de la classe du modele
namespace record {
using namespace std;
namespace Soiltemperature {
using namespace vle::discrete_time;
class Soillayertemperature: public DiscreteTimeDyn {
public:
    Soillayertemperature(const vd::DynamicsInit& atom, const vd::InitEventList& events) : DiscreteTimeDyn(atom, events)
    {
        // Ces parametres ont une valeur par defaut utilise si la condition n'est pas definie
        noOfSoilLayers = (events.exist("noOfSoilLayers")) ? vv::toInteger(events.get("noOfSoilLayers")) : 20;
        noOfTempLayers = (events.exist("noOfTempLayers")) ? vv::toInteger(events.get("noOfTempLayers")) : 22;
        noOfTempLayersPlus1 = (events.exist("noOfTempLayersPlus1")) ? vv::toInteger(events.get("noOfTempLayersPlus1")) : 23;
        timeStep = (events.exist("timeStep")) ? vv::toDouble(events.get("timeStep")) : 1.0;
        soilMoistureConst = (events.exist("soilMoistureConst")) ? vv::toMatrix(events.get("soilMoistureConst")) : ;
        baseTemp = (events.exist("baseTemp")) ? vv::toDouble(events.get("baseTemp")) : 9.5;
        initialSurfaceTemp = (events.exist("initialSurfaceTemp")) ? vv::toDouble(events.get("initialSurfaceTemp")) : 10.0;
        densityAir = (events.exist("densityAir")) ? vv::toDouble(events.get("densityAir")) : 1.25;
        specificHeatCapacityAir = (events.exist("specificHeatCapacityAir")) ? vv::toDouble(events.get("specificHeatCapacityAir")) : 1005.0;
        densityHumus = (events.exist("densityHumus")) ? vv::toDouble(events.get("densityHumus")) : 1300.0;
        specificHeatCapacityHumus = (events.exist("specificHeatCapacityHumus")) ? vv::toDouble(events.get("specificHeatCapacityHumus")) : 1920.0;
        densityWater = (events.exist("densityWater")) ? vv::toDouble(events.get("densityWater")) : 1000.0;
        specificHeatCapacityWater = (events.exist("specificHeatCapacityWater")) ? vv::toDouble(events.get("specificHeatCapacityWater")) : 4192.0;
        quartzRawDensity = (events.exist("quartzRawDensity")) ? vv::toDouble(events.get("quartzRawDensity")) : 2650.0;
        specificHeatCapacityQuartz = (events.exist("specificHeatCapacityQuartz")) ? vv::toDouble(events.get("specificHeatCapacityQuartz")) : 750.0;
        nTau = (events.exist("nTau")) ? vv::toDouble(events.get("nTau")) : 0.65;
        layerThickness = (events.exist("layerThickness")) ? vv::toMatrix(events.get("layerThickness")) : ;
        soilBulkDensity = (events.exist("soilBulkDensity")) ? vv::toMatrix(events.get("soilBulkDensity")) : ;
        saturation = (events.exist("saturation")) ? vv::toMatrix(events.get("saturation")) : ;
        soilOrganicMatter = (events.exist("soilOrganicMatter")) ? vv::toMatrix(events.get("soilOrganicMatter")) : ;
        //  Variables gérées par ce composant
        soilTemperature.init(this,"soilTemperature", events);
        //  Variables gérées par un autre composant
        soilSurfaceTemperature.init(this,"soilSurfaceTemperature", events);
        V.init(this,"V", events);
        B.init(this,"B", events);
        volumeMatrix.init(this,"volumeMatrix", events);
        volumeMatrixOld.init(this,"volumeMatrixOld", events);
        matrixPrimaryDiagonal.init(this,"matrixPrimaryDiagonal", events);
        matrixSecondaryDiagonal.init(this,"matrixSecondaryDiagonal", events);
        heatConductivity.init(this,"heatConductivity", events);
        heatConductivityMean.init(this,"heatConductivityMean", events);
        heatCapacity.init(this,"heatCapacity", events);
        solution.init(this,"solution", events);
        matrixDiagonal.init(this,"matrixDiagonal", events);
        matrixLowerTriangle.init(this,"matrixLowerTriangle", events);
        heatFlow.init(this,"heatFlow", events);
    }
    /**
    * @brief Destructeur de la classe du modèle.
    **/
    virtual ~Soillayertemperature() {};
    /**
    * @brief Methode de calcul effectuée à chaque pas de temps
    * @param time la date du pas de temps courant
    */
    virtual void compute(const vd::Time& /*time*/)
    {
        soilTemperature = new double[0.0];
        V = new double[0.0];
        B = new double[0.0];
        volumeMatrix = new double[0.0];
        volumeMatrixOld = new double[0.0];
        matrixPrimaryDiagonal = new double[0.0];
        matrixSecondaryDiagonal = new double[0.0];
        heatConductivity = new double[0.0];
        heatConductivityMean = new double[0.0];
        heatCapacity = new double[0.0];
        solution = new double[0.0];
        matrixDiagonal = new double[0.0];
        matrixLowerTriangle = new double[0.0];
        heatFlow = new double[0.0];
        int groundLayer;
        int bottomLayer;
        double lti_1;
        double lti;
        double ts;
        double dw;
        double cw;
        double dq;
        double cq;
        double da;
        double ca;
        double dh;
        double ch;
        double sbdi;
        double smi;
        double sati;
        double somi;
        double hci_1;
        double hci;
        int i;
        for (i=0 ; i!=noOfSoilLayers ; i+=1)
        {
            soilTemperature()[i] = (1.0 - (float(i) / noOfSoilLayers)) * initialSurfaceTemp + (float(i) / noOfSoilLayers * baseTemp);
        }
        groundLayer = noOfTempLayers - 2;
        bottomLayer = noOfTempLayers - 1;
        layerThickness[groundLayer] = 2.0 * layerThickness[(groundLayer - 1)];
        layerThickness[bottomLayer] = 1.0;
        soilTemperature()[groundLayer] = (soilTemperature()[groundLayer - 1] + baseTemp) * 0.5;
        soilTemperature()[bottomLayer] = baseTemp;
        V()[0] = layerThickness[0];
        B()[0] = 2.0 / layerThickness[0];
        for (i=1 ; i!=noOfTempLayers ; i+=1)
        {
            lti_1 = layerThickness[i - 1];
            lti = layerThickness[i];
            B()[i] = 2.0 / (lti + lti_1);
            V()[i] = lti * nTau;
        }
        ts = timeStep;
        dw = densityWater;
        cw = specificHeatCapacityWater;
        dq = quartzRawDensity;
        cq = specificHeatCapacityQuartz;
        da = densityAir;
        ca = specificHeatCapacityAir;
        dh = densityHumus;
        ch = specificHeatCapacityHumus;
        for (i=0 ; i!=noOfSoilLayers ; i+=1)
        {
            sbdi = soilBulkDensity[i];
            smi = soilMoistureConst[i];
            heatConductivity()[i] = (3.0 * (sbdi / 1000.0) - 1.7) * 0.001 / (1.0 + ((11.5 - (5.0 * (sbdi / 1000.0))) * std::exp(-50.0 * std::pow(smi / (sbdi / 1000.0), 1.5)))) * 86400.0 * ts * 100.0 * 4.184;
            sati = saturation[i];
            somi = soilOrganicMatter[i] / da * sbdi;
            heatCapacity()[i] = smi * dw * cw + ((sati - smi) * da * ca) + (somi * dh * ch) + ((1.0 - sati - somi) * dq * cq);
        }
        heatCapacity()[groundLayer] = heatCapacity()[groundLayer - 1];
        heatCapacity()[bottomLayer] = heatCapacity()[groundLayer];
        heatConductivity()[groundLayer] = heatConductivity()[groundLayer - 1];
        heatConductivity()[bottomLayer] = heatConductivity()[groundLayer];
        soilSurfaceTemperature = initialSurfaceTemp;
        heatConductivityMean()[0] = heatConductivity()[0];
        for (i=1 ; i!=noOfTempLayers ; i+=1)
        {
            lti_1 = layerThickness[i - 1];
            lti = layerThickness[i];
            hci_1 = heatConductivity()[i - 1];
            hci = heatConductivity()[i];
            heatConductivityMean()[i] = (lti_1 * hci_1 + (lti * hci)) / (lti + lti_1);
        }
        for (i=0 ; i!=noOfTempLayers ; i+=1)
        {
            volumeMatrix()[i] = V()[i] * heatCapacity()[i];
            volumeMatrixOld()[i] = volumeMatrix()[i];
            matrixSecondaryDiagonal()[i] = -B()[i] * heatConductivityMean()[i];
        }
        matrixSecondaryDiagonal()[bottomLayer + 1] = 0.0;
        for (i=0 ; i!=noOfTempLayers ; i+=1)
        {
            matrixPrimaryDiagonal()[i] = volumeMatrix()[i] - matrixSecondaryDiagonal()[i] - matrixSecondaryDiagonal()[i + 1];
        }
    }
    /**
    * @brief Methode de calcul effectuée à chaque pas de temps
    * @param time la date du pas de temps courant
    */
    virtual void compute(const vd::Time& /*time*/)
    {
        int groundLayer;
        int bottomLayer;
        int i;
        int j;
        int j_1;
        groundLayer = noOfTempLayers - 2;
        bottomLayer = noOfTempLayers - 1;
        heatFlow()[0] = soilSurfaceTemperature() * B()[0] * heatConductivityMean()[0];
        for (i=0 ; i!=noOfTempLayers ; i+=1)
        {
            solution()[i] = (volumeMatrixOld()[i] + ((volumeMatrix()[i] - volumeMatrixOld()[i]) / layerThickness[i])) * soilTemperature()[i] + heatFlow()[i];
        }
        matrixDiagonal()[0] = matrixPrimaryDiagonal()[0];
        for (i=1 ; i!=noOfTempLayers ; i+=1)
        {
            matrixLowerTriangle()[i] = matrixSecondaryDiagonal()[i] / matrixDiagonal()[(i - 1)];
            matrixDiagonal()[i] = matrixPrimaryDiagonal()[i] - (matrixLowerTriangle()[i] * matrixSecondaryDiagonal()[i]);
        }
        for (i=1 ; i!=noOfTempLayers ; i+=1)
        {
            solution()[i] = solution()[i] - (matrixLowerTriangle()[i] * solution()[(i - 1)]);
        }
        solution()[bottomLayer] = solution()[bottomLayer] / matrixDiagonal()[bottomLayer];
        for (i=0 ; i!=bottomLayer ; i+=1)
        {
            j = bottomLayer - 1 - i;
            j_1 = j + 1;
            solution()[j] = solution()[j] / matrixDiagonal()[j] - (matrixLowerTriangle()[j_1] * solution()[j_1]);
        }
        for (i=0 ; i!=noOfTempLayers ; i+=1)
        {
            soilTemperature()[i] = solution()[i];
        }
        for (i=0 ; i!=noOfSoilLayers ; i+=1)
        {
            volumeMatrixOld()[i] = volumeMatrix()[i];
        }
        volumeMatrixOld()[groundLayer] = volumeMatrix()[groundLayer];
        volumeMatrixOld()[bottomLayer] = volumeMatrix()[bottomLayer];
    }
private:
    //Variables d'etat
    /**
    * @brief soilTemperature (°C)
    */
    Var soilTemperature;

    //Entrées
    /**
        * @brief current soilSurfaceTemperature (°C)
        */
    Var soilSurfaceTemperature;/**
        * @brief V (°C)
        */
    Var V;/**
        * @brief B (°C)
        */
    Var B;/**
        * @brief volumeMatrix (°C)
        */
    Var volumeMatrix;/**
        * @brief volumeMatrixOld (°C)
        */
    Var volumeMatrixOld;/**
        * @brief matrixPrimaryDiagonal (°C)
        */
    Var matrixPrimaryDiagonal;/**
        * @brief matrixSecondaryDiagonal (°C)
        */
    Var matrixSecondaryDiagonal;/**
        * @brief heatConductivity (°C)
        */
    Var heatConductivity;/**
        * @brief heatConductivityMean (°C)
        */
    Var heatConductivityMean;/**
        * @brief heatCapacity (°C)
        */
    Var heatCapacity;/**
        * @brief solution (°C)
        */
    Var solution;/**
        * @brief matrixDiagonal (°C)
        */
    Var matrixDiagonal;/**
        * @brief matrixLowerTriangle (°C)
        */
    Var matrixLowerTriangle;/**
        * @brief heatFlow (°C)
        */
    Var heatFlow;

    //Paramètres du modele
    /**
    * @brief noOfSoilLayers (dimensionless)
    */
    int noOfSoilLayers;
    /**
    * @brief noOfTempLayers=noOfSoilLayers+2 (dimensionless)
    */
    int noOfTempLayers;
    /**
    * @brief for matrixSecondaryDiagonal (dimensionless)
    */
    int noOfTempLayersPlus1;
    /**
    * @brief timeStep (dimensionless)
    */
    double timeStep;
    /**
    * @brief constant soilmoisture during the model run (m**3/m**3)
    */
    std::vector<double>  soilMoistureConst;
    /**
    * @brief baseTemperature (°C)
    */
    double baseTemp;
    /**
    * @brief initialSurfaceTemperature (°C)
    */
    double initialSurfaceTemp;
    /**
    * @brief DensityAir (kg/m**3)
    */
    double densityAir;
    /**
    * @brief SpecificHeatCapacityAir (J/kg/K)
    */
    double specificHeatCapacityAir;
    /**
    * @brief DensityHumus (kg/m**3)
    */
    double densityHumus;
    /**
    * @brief SpecificHeatCapacityHumus (J/kg/K)
    */
    double specificHeatCapacityHumus;
    /**
    * @brief DensityWater (kg/m**3)
    */
    double densityWater;
    /**
    * @brief SpecificHeatCapacityWater (J/kg/K)
    */
    double specificHeatCapacityWater;
    /**
    * @brief QuartzRawDensity (kg/m**3)
    */
    double quartzRawDensity;
    /**
    * @brief SpecificHeatCapacityQuartz (J/kg/K)
    */
    double specificHeatCapacityQuartz;
    /**
    * @brief NTau (?)
    */
    double nTau;
    /**
    * @brief layerThickness (m)
    */
    std::vector<double>  layerThickness;
    /**
    * @brief bulkDensity (kg/m**3)
    */
    std::vector<double>  soilBulkDensity;
    /**
    * @brief saturation (m**3/m**3)
    */
    std::vector<double>  saturation;
    /**
    * @brief soilOrganicMatter (m**3/m**3)
    */
    std::vector<double>  soilOrganicMatter;
};
}
}
DECLARE_DYNAMICS(record::Soiltemperature::Soillayertemperature); // balise specifique VLE