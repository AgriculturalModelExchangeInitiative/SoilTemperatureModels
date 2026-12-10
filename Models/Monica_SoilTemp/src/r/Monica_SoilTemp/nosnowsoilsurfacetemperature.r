library(gsubfn)

#' Soil surface temperature
#'
#' This function compute the Soil surface temperature
#' @param tmin (°C) the days min air temperature exogenous (, -50.0-70.0) 
#' @param tmax (°C) the days max air temperature exogenous (, -50.0-70.0) 
#' @param globrad (MJ/m**2/d) the days global radiation exogenous (0.0, 0.0-30.0) 
#' @param soilCoverage (dimensionless) soilCoverage exogenous (0.0, 0.0-) 
#' @param dampingFactor (dimensionless) dampingFactor constant (0.8, -) 
#' @param soilSurfaceTemperature (°C) soilSurfaceTemperature of previous day state (0.0, -) 
#'
#' @return
#' \describe{
#'   \item{soilSurfaceTemperature (°C)}{soilSurfaceTemperature state (-)} 
#' }
#' @export
model_nosnowsoilsurfacetemperature <- function (tmin,
         tmax,
         globrad,
         soilCoverage,
         dampingFactor,
         soilSurfaceTemperature){
    shadingCoefficient <- 0.0
    rad <- 0.0
    rad <- max(8.33, globrad)
    shadingCoefficient <- 0.1 + (soilCoverage * dampingFactor + ((1 - soilCoverage) * (1 - dampingFactor)))
    soilSurfaceTemperature <- (1.0 - shadingCoefficient) * (tmin + ((tmax - tmin) * (0.03 * rad) ^ 0.5)) + (shadingCoefficient * soilSurfaceTemperature)
    if (soilSurfaceTemperature < 0.0)
    {
        soilSurfaceTemperature <- soilSurfaceTemperature * 0.5
    }
    return (list('soilSurfaceTemperature' = soilSurfaceTemperature))
}