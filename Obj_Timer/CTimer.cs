using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;

namespace Obj_Timer
{
    public class CTimer
    {
        #region 외부함수
        [DllImport("kernel32.dll")]
        extern static short QueryPerformanceCounter(ref long x);
        [DllImport("kernel32.dll")]
        extern static short QueryPerformanceFrequency(ref long x);
        #endregion

        #region 멤버변수
        // private const long	PC_CLOCK = 3579545;
        private long lngFreq = 0;	// 카운터 주파수
        #endregion

        #region 생성자
        /// <summary>
        /// 생성자
        /// </summary>
        public CTimer()
        {
            QueryPerformanceFrequency(ref lngFreq);  // 카운터 주파수의 취득
        }
        #endregion

        #region 소멸자
        /// <summary>
        /// 소멸자
        /// </summary>
        public void Finalization()
        {
        }
        #endregion

        #region 메서드
        /// <summary>
        /// 시간의 취득
        /// </summary>
        public long GetTimeNow()
        {
            long lngTimeNow = 0;
            QueryPerformanceCounter(ref lngTimeNow);
            lngTimeNow = 1000 * lngTimeNow / lngFreq;
            return lngTimeNow;
        }

        /// <summary>
        /// 시간 차이를 취득
        /// </summary>
        public long GetTimeDiff(long lngTimeBefore)
        {
            long lngTimeNow = 0;
            long lngTimeDiff;
            QueryPerformanceCounter(ref lngTimeNow);
            lngTimeDiff = (1000 * lngTimeNow / lngFreq) - lngTimeBefore;
            return lngTimeDiff;
        }
        #endregion

    }
}