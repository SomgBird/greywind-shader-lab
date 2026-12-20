#ifndef GREYWIND_TIDEBAND
#define GREYWIND_TIDEBAND
// World heights and distances in metres. Return a finite mask in [0,1].
void TideBand_float(float Level, float Height, float Width, float Softness, out float Mask)
{
    // Work L03.1: inspect both transitions separately, including Softness = 0.
    Mask = 0;
}
#endif
