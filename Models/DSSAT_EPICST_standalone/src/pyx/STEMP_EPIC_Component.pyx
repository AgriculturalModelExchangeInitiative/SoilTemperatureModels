from datetime import datetime
from math import *
from DSSAT_EPICST_standalone.stemp_epic import model_stemp_epic, init_stemp_epic
def model_stemp_epic_(float TAV,
      float RAIN,
      float DUL[NL],
      int WetDay[30],
      float SRFTEMP,
      int NDays,
      float BIOMAS,
      int NL,
      int NLAYR,
      float ST[NL],
      float SNOW,
      float TMA[5],
      float DS[NL],
      str ISWWAT,
      float BD[NL],
      float TAVG,
      float LL[NL],
      float DEPIR,
      float DLAYR[NL],
      float TDL,
      float MULCHMASS,
      float TMAX,
      float TMIN,
      float X2_PREV,
      float DSMID[NL],
      float TAMP,
      float CUMDPT,
      float SW[NL]):
    CUMDPT, DSMID, TDL, TMA, NDays, WetDay, X2_PREV, SRFTEMP, ST = model_stemp_epic(NL,ISWWAT,BD,DLAYR,DS,DUL,LL,NLAYR,TAMP,RAIN,SW,TAVG,TMAX,TMIN,TAV,CUMDPT,DSMID,TDL,TMA,NDays,WetDay,X2_PREV,SRFTEMP,ST,DEPIR,BIOMAS,MULCHMASS,SNOW)

    return (CUMDPT, DSMID, TDL, TMA, NDays, WetDay, X2_PREV, SRFTEMP, ST)

def init_stemp_epic_(int NL,
                       str ISWWAT,
                       float BD[NL],
                       float DLAYR[NL],
                       float DS[NL],
                       float DUL[NL],
                       float LL[NL],
                       int NLAYR,
                       float TAMP,
                       float RAIN,
                       float SW[NL],
                       float TAVG,
                       float TMAX,
                       float TMIN,
                       float TAV,
                       float DEPIR,
                       float BIOMAS,
                       float MULCHMASS,
                       float SNOW):

    cdef int WetDay[30]
    cdef float SRFTEMP
    cdef int NDays
    cdef float ST[NL]
    cdef float TMA[5]
    cdef float TDL
    cdef float X2_PREV
    cdef float DSMID[NL]
    cdef float CUMDPT
    CUMDPT, DSMID, TDL, TMA, NDays, WetDay, X2_PREV, SRFTEMP, ST = init_stemp_epic(NL, ISWWAT, BD, DLAYR, DS, DUL, LL, NLAYR, TAMP, RAIN, SW, TAVG, TMAX, TMIN, TAV, DEPIR, BIOMAS, MULCHMASS, SNOW)
    return (CUMDPT, DSMID, TDL, TMA, NDays, WetDay, X2_PREV, SRFTEMP, ST)
