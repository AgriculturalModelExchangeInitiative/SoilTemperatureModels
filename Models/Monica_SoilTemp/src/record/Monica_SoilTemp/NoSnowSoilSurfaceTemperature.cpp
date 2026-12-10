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
class Nosnowsoilsurfacetemperature: public DiscreteTimeDyn {
public:
    Nosnowsoilsurfacetemperature(const vd::DynamicsInit& atom, const vd::InitEventList& events) : DiscreteTimeDyn(atom, events)
    {
        // Ces parametres ont une valeur par defaut utilise si la condition n'est pas definie
        dampingFactor = (events.exist("dampingFactor")) ? vv::toDouble(events.get("dampingFactor")) : 0.8;
        //  Variables gérées par ce composant
        soilSurfaceTemperature.init(this,"soilSurfaceTemperature", events);
        //  Variables gérées par un autre composant
        tmin.init(this,"tmin", events);
        tmax.init(this,"tmax", events);
        globrad.init(this,"globrad", events);
        soilCoverage.init(this,"soilCoverage", events);
    }
    /**
    * @brief Destructeur de la classe du modèle.
    **/
    virtual ~Nosnowsoilsurfacetemperature() {};
    /**
    * @brief Methode de calcul effectuée à chaque pas de temps
    * @param time la date du pas de temps courant
    */
    virtual void compute(const vd::Time& /*time*/)
    {
        double shadingCoefficient;
        double rad;
        rad = std::max(8.33, globrad());
        shadingCoefficient = 0.1 + (soilCoverage() * dampingFactor + ((1 - soilCoverage()) * (1 - dampingFactor)));
        soilSurfaceTemperature = (1.0 - shadingCoefficient) * (tmin() + ((tmax() - tmin()) * std::pow(0.03 * rad, 0.5))) + (shadingCoefficient * soilSurfaceTemperature());
        if (soilSurfaceTemperature() < 0.0)
        {
            soilSurfaceTemperature = soilSurfaceTemperature() * 0.5;
        }
    }
private:
    //Variables d'etat
    /**
    * @brief soilSurfaceTemperature of previous day (°C)
    */
    Var soilSurfaceTemperature;

    //Entrées
    /**
        * @brief the days min air temperature (°C)
        */
    Var tmin;/**
        * @brief the days max air temperature (°C)
        */
    Var tmax;/**
        * @brief the days global radiation (MJ/m**2/d)
        */
    Var globrad;/**
        * @brief soilCoverage (dimensionless)
        */
    Var soilCoverage;

    //Paramètres du modele
    /**
    * @brief dampingFactor (dimensionless)
    */
    double dampingFactor;
};
}
}
DECLARE_DYNAMICS(record::Soiltemperature::Nosnowsoilsurfacetemperature); // balise specifique VLE