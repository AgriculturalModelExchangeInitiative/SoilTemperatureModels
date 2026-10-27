library(gsubfn)

#' Soil surface temperature with potential snow cover
#'
#' This function compute the Soil surface temperature with potential snow cover
#' @param noSnowSoilSurfaceTemperature (°C) soilSurfaceTemperature without snow auxiliary (0.0, -) 
#' @param soilSurfaceTemperatureBelowSnow (°C) soilSurfaceTemperature below snow cover exogenous (0.0, -) 
#' @param hasSnowCover (dimensionless) is soil covered by snow exogenous (false, -) 
#'
#' @return
#' \describe{
#'   \item{soilSurfaceTemperature (°C)}{soilSurfaceTemperature state (-)} 
#' }
#' @export
model_withsnowsoilsurfacetemperature <- function (noSnowSoilSurfaceTemperature,
         soilSurfaceTemperatureBelowSnow,
         hasSnowCover){
    soilSurfaceTemperature <- 0.0
    if (hasSnowCover)
    {
        soilSurfaceTemperature <- soilSurfaceTemperatureBelowSnow
    }
    else
    {
        soilSurfaceTemperature <- noSnowSoilSurfaceTemperature
    }
    return (list('soilSurfaceTemperature' = soilSurfaceTemperature))
}