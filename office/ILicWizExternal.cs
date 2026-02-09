using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000DE RID: 222
	[Guid("4CAC6328-B9B0-11D3-8D59-0050048384E3")]
	[TypeLibType(4304)]
	[ComImport]
	public interface ILicWizExternal
	{
		// Token: 0x060007D4 RID: 2004
		[DispId(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintHtmlDocument([MarshalAs(UnmanagedType.IUnknown)] [In] object punkHtmlDoc);

		// Token: 0x060007D5 RID: 2005
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InvokeDateTimeApplet();

		// Token: 0x060007D6 RID: 2006
		[DispId(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string FormatDate([In] DateTime date, [MarshalAs(UnmanagedType.BStr)] [In] string pFormat = "");

		// Token: 0x060007D7 RID: 2007
		[DispId(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ShowHelp([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object pvarId);

		// Token: 0x060007D8 RID: 2008
		[DispId(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Terminate();

		// Token: 0x060007D9 RID: 2009
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DisableVORWReminder([In] int BPC);

		// Token: 0x060007DA RID: 2010
		[DispId(7)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string SaveReceipt([MarshalAs(UnmanagedType.BStr)] [In] string bstrReceipt);

		// Token: 0x060007DB RID: 2011
		[DispId(8)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OpenInDefaultBrowser([MarshalAs(UnmanagedType.BStr)] [In] string bstrUrl);

		// Token: 0x060007DC RID: 2012
		[DispId(9)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int MsoAlert([MarshalAs(UnmanagedType.BStr)] [In] string bstrText, [MarshalAs(UnmanagedType.BStr)] [In] string bstrButtons, [MarshalAs(UnmanagedType.BStr)] [In] string bstrIcon);

		// Token: 0x060007DD RID: 2013
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int DepositPidKey([MarshalAs(UnmanagedType.BStr)] [In] string bstrKey, [In] int fMORW);

		// Token: 0x060007DE RID: 2014
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WriteLog([MarshalAs(UnmanagedType.BStr)] [In] string bstrMessage);

		// Token: 0x060007DF RID: 2015
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResignDpc([MarshalAs(UnmanagedType.BStr)] [In] string bstrProductCode);

		// Token: 0x060007E0 RID: 2016
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResetPID();

		// Token: 0x060007E1 RID: 2017
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetDialogSize([In] int dx, [In] int dy);

		// Token: 0x060007E2 RID: 2018
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int VerifyClock([In] int lMode);

		// Token: 0x060007E3 RID: 2019
		[DispId(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SortSelectOptions([MarshalAs(UnmanagedType.IDispatch)] [In] object pdispSelect);

		// Token: 0x060007E4 RID: 2020
		[DispId(17)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InternetDisconnect();

		// Token: 0x060007E5 RID: 2021
		[DispId(18)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int GetConnectedState();

		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x060007E6 RID: 2022
		[DispId(20)]
		int Context { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x060007E7 RID: 2023
		[DispId(21)]
		object Validator { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x060007E8 RID: 2024
		[DispId(22)]
		object LicAgent { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x060007E9 RID: 2025
		[DispId(23)]
		string CountryInfo { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000452 RID: 1106
		// (set) Token: 0x060007EA RID: 2026
		[DispId(24)]
		int WizardVisible { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000453 RID: 1107
		// (set) Token: 0x060007EB RID: 2027
		[DispId(25)]
		string WizardTitle { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x060007EC RID: 2028
		[DispId(26)]
		int AnimationEnabled { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000455 RID: 1109
		// (set) Token: 0x060007ED RID: 2029
		[DispId(27)]
		int CurrentHelpId { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x060007EE RID: 2030
		[DispId(28)]
		string OfficeOnTheWebUrl { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
