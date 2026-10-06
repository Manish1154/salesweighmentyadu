using System;
using System.Runtime.InteropServices;

namespace PalikaServerApplication
{
	public static class RWDev1
	{
		private const string DLLNAME = "UHFReader18_1.dll";

		[DllImport("UHFReader18_1.dll", CallingConvention=CallingConvention.StdCall, CharSet=CharSet.None, ExactSpelling=false)]
		public static extern int CloseNetPort(int PortHandle);

		[DllImport("UHFReader18_1.dll", CallingConvention=CallingConvention.StdCall, CharSet=CharSet.None, ExactSpelling=false)]
		public static extern int Inventory_G2(ref byte fComAdr, byte AdrTID, byte LenTID, byte TIDFlag, byte[] EPC, ref int Totallen, ref int CardNum, int fOpenCom);

		[DllImport("UHFReader18_1.dll", CallingConvention=CallingConvention.StdCall, CharSet=CharSet.None, ExactSpelling=false)]
		public static extern int OpenNetPort(int Port, string IPaddr, ref byte ComAddr, ref int PortHandle);

		[DllImport("UHFReader18_1.dll", CallingConvention=CallingConvention.StdCall, CharSet=CharSet.None, ExactSpelling=false)]
		public static extern int SetRelay(ref byte fComAdr, byte RealyStatus, int fOpenCom);

		[DllImport("UHFReader18_1.dll", CallingConvention=CallingConvention.StdCall, CharSet=CharSet.None, ExactSpelling=false)]
		public static extern int StopRelay(ref byte fComAdr, byte RealyStatus, int fOpenCom);

		[DllImport("UHFReader18_1.dll", CallingConvention = CallingConvention.StdCall)]
		public static extern int AutoOpenComPort(ref int Port, ref byte ComAddr, byte Baud, ref int PortHandle);
		[DllImport("UHFReader18_1.dll", CallingConvention = CallingConvention.StdCall)]
		public static extern int CloseComPort();
	}
}