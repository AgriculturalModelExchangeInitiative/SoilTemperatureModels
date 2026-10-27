// @@tagdynamic@@
// @@tagdepends: vle.discrete-time @@endtagdepends

#include <vle/DiscreteTime.hpp>
namespace vd = vle::devs;
namespace vv = vle::value;
// Definition du namespace de la classe du modele
namespace record {
using namespace std;
namespace Soiltemperaturecomp {
using namespace vle::discrete_time;
class Withsnowsoilsurfacetemperature: public DiscreteTimeDyn {
public:
    Withsnowsoilsurfacetemperature(const vd::DynamicsInit& atom, const vd::InitEventList& events) : DiscreteTimeDyn(atom, events)
    {
        // Ces parametres ont une valeur par defaut utilise si la condition n'est pas definie
        //  Variables gérées par ce composant
        soilSurfaceTemperature.init(this,"soilSurfaceTemperature", events);
        //  Variables gérées par un autre composant
        noSnowSoilSurfaceTemperature.init(this,"noSnowSoilSurfaceTemperature", events);
        soilSurfaceTemperatureBelowSnow.init(this,"soilSurfaceTemperatureBelowSnow", events);
        hasSnowCover.init(this,"hasSnowCover", events);
    }
    /**
    * @brief Destructeur de la classe du modèle.
    **/
    virtual ~Withsnowsoilsurfacetemperature() {};
    /**
    * @brief Methode de calcul effectuée à chaque pas de temps
    * @param time la date du pas de temps courant
    */
    virtual void compute(const vd::Time& /*time*/)
    {
        if (hasSnowCover())
        {
            soilSurfaceTemperature = soilSurfaceTemperatureBelowSnow();
        }
        else
        {
            soilSurfaceTemperature = noSnowSoilSurfaceTemperature();
        }
    }
private:
    //Variables d'etat
    /**
    * @brief soilSurfaceTemperature (°C)
    */
    Var soilSurfaceTemperature;

    //Entrées
    /**
        * @brief soilSurfaceTemperature without snow (°C)
        */
    Var noSnowSoilSurfaceTemperature;/**
        * @brief soilSurfaceTemperature below snow cover (°C)
        */
    Var soilSurfaceTemperatureBelowSnow;/**
        * @brief is soil covered by snow (dimensionless)
        */
    Var hasSnowCover;

    //Paramètres du modele
};
}
}
DECLARE_DYNAMICS(record::Soiltemperaturecomp::Withsnowsoilsurfacetemperature); // balise specifique VLE