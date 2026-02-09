using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000E0 RID: 224
	[TypeLibType(4304)]
	[Guid("00194002-D9C3-11D3-8D59-0050048384E3")]
	[ComImport]
	public interface ILicAgent
	{
		// Token: 0x060007F2 RID: 2034
		[DispId(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		uint Initialize([In] uint dwBPC, [In] uint dwMode, [MarshalAs(UnmanagedType.BStr)] [In] string bstrLicSource);

		// Token: 0x060007F3 RID: 2035
		[DispId(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetFirstName();

		// Token: 0x060007F4 RID: 2036
		[DispId(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetFirstName([MarshalAs(UnmanagedType.BStr)] [In] string bstrNewVal);

		// Token: 0x060007F5 RID: 2037
		[DispId(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetLastName();

		// Token: 0x060007F6 RID: 2038
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetLastName([MarshalAs(UnmanagedType.BStr)] [In] string bstrNewVal);

		// Token: 0x060007F7 RID: 2039
		[DispId(7)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetOrgName();

		// Token: 0x060007F8 RID: 2040
		[DispId(8)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetOrgName([MarshalAs(UnmanagedType.BStr)] [In] string bstrNewVal);

		// Token: 0x060007F9 RID: 2041
		[DispId(9)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetEmail();

		// Token: 0x060007FA RID: 2042
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetEmail([MarshalAs(UnmanagedType.BStr)] [In] string bstrNewVal);

		// Token: 0x060007FB RID: 2043
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetPhone();

		// Token: 0x060007FC RID: 2044
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetPhone([MarshalAs(UnmanagedType.BStr)] [In] string bstrNewVal);

		// Token: 0x060007FD RID: 2045
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetAddress1();

		// Token: 0x060007FE RID: 2046
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetAddress1([MarshalAs(UnmanagedType.BStr)] [In] string bstrNewVal);

		// Token: 0x060007FF RID: 2047
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetCity();

		// Token: 0x06000800 RID: 2048
		[DispId(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetCity([MarshalAs(UnmanagedType.BStr)] [In] string bstrNewVal);

		// Token: 0x06000801 RID: 2049
		[DispId(17)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetState();

		// Token: 0x06000802 RID: 2050
		[DispId(18)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetState([MarshalAs(UnmanagedType.BStr)] [In] string bstrNewVal);

		// Token: 0x06000803 RID: 2051
		[DispId(19)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetCountryCode();

		// Token: 0x06000804 RID: 2052
		[DispId(20)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetCountryCode([MarshalAs(UnmanagedType.BStr)] [In] string bstrNewVal);

		// Token: 0x06000805 RID: 2053
		[DispId(21)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetCountryDesc();

		// Token: 0x06000806 RID: 2054
		[DispId(22)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetCountryDesc([MarshalAs(UnmanagedType.BStr)] [In] string bstrNewVal);

		// Token: 0x06000807 RID: 2055
		[DispId(23)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetZip();

		// Token: 0x06000808 RID: 2056
		[DispId(24)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetZip([MarshalAs(UnmanagedType.BStr)] [In] string bstrNewVal);

		// Token: 0x06000809 RID: 2057
		[DispId(25)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		uint GetIsoLanguage();

		// Token: 0x0600080A RID: 2058
		[DispId(26)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetIsoLanguage([In] uint dwNewVal);

		// Token: 0x0600080B RID: 2059
		[DispId(32)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetMSUpdate();

		// Token: 0x0600080C RID: 2060
		[DispId(33)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetMSUpdate([MarshalAs(UnmanagedType.BStr)] [In] string bstrNewVal);

		// Token: 0x0600080D RID: 2061
		[DispId(34)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetMSOffer();

		// Token: 0x0600080E RID: 2062
		[DispId(35)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetMSOffer([MarshalAs(UnmanagedType.BStr)] [In] string bstrNewVal);

		// Token: 0x0600080F RID: 2063
		[DispId(36)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetOtherOffer();

		// Token: 0x06000810 RID: 2064
		[DispId(37)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetOtherOffer([MarshalAs(UnmanagedType.BStr)] [In] string bstrNewVal);

		// Token: 0x06000811 RID: 2065
		[DispId(38)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetAddress2();

		// Token: 0x06000812 RID: 2066
		[DispId(39)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetAddress2([MarshalAs(UnmanagedType.BStr)] [In] string bstrNewVal);

		// Token: 0x06000813 RID: 2067
		[DispId(40)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		uint CheckSystemClock();

		// Token: 0x06000814 RID: 2068
		[DispId(41)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		DateTime GetExistingExpiryDate();

		// Token: 0x06000815 RID: 2069
		[DispId(42)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		DateTime GetNewExpiryDate();

		// Token: 0x06000816 RID: 2070
		[DispId(43)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetBillingFirstName();

		// Token: 0x06000817 RID: 2071
		[DispId(44)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetBillingFirstName([MarshalAs(UnmanagedType.BStr)] [In] string bstrNewVal);

		// Token: 0x06000818 RID: 2072
		[DispId(45)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetBillingLastName();

		// Token: 0x06000819 RID: 2073
		[DispId(46)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetBillingLastName([MarshalAs(UnmanagedType.BStr)] [In] string bstrNewVal);

		// Token: 0x0600081A RID: 2074
		[DispId(47)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetBillingPhone();

		// Token: 0x0600081B RID: 2075
		[DispId(48)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetBillingPhone([MarshalAs(UnmanagedType.BStr)] [In] string bstrNewVal);

		// Token: 0x0600081C RID: 2076
		[DispId(49)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetBillingAddress1();

		// Token: 0x0600081D RID: 2077
		[DispId(50)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetBillingAddress1([MarshalAs(UnmanagedType.BStr)] [In] string bstrNewVal);

		// Token: 0x0600081E RID: 2078
		[DispId(51)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetBillingAddress2();

		// Token: 0x0600081F RID: 2079
		[DispId(52)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetBillingAddress2([MarshalAs(UnmanagedType.BStr)] [In] string bstrNewVal);

		// Token: 0x06000820 RID: 2080
		[DispId(53)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetBillingCity();

		// Token: 0x06000821 RID: 2081
		[DispId(54)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetBillingCity([MarshalAs(UnmanagedType.BStr)] [In] string bstrNewVal);

		// Token: 0x06000822 RID: 2082
		[DispId(55)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetBillingState();

		// Token: 0x06000823 RID: 2083
		[DispId(56)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetBillingState([MarshalAs(UnmanagedType.BStr)] [In] string bstrNewVal);

		// Token: 0x06000824 RID: 2084
		[DispId(57)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetBillingCountryCode();

		// Token: 0x06000825 RID: 2085
		[DispId(58)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetBillingCountryCode([MarshalAs(UnmanagedType.BStr)] [In] string bstrNewVal);

		// Token: 0x06000826 RID: 2086
		[DispId(59)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetBillingZip();

		// Token: 0x06000827 RID: 2087
		[DispId(60)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetBillingZip([MarshalAs(UnmanagedType.BStr)] [In] string bstrNewVal);

		// Token: 0x06000828 RID: 2088
		[DispId(61)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		uint SaveBillingInfo([In] int bSave);

		// Token: 0x06000829 RID: 2089
		[DispId(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int IsCCRenewalCountry([MarshalAs(UnmanagedType.BStr)] [In] string bstrCountryCode);

		// Token: 0x0600082A RID: 2090
		[DispId(65)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetVATLabel([MarshalAs(UnmanagedType.BStr)] [In] string bstrCountryCode);

		// Token: 0x0600082B RID: 2091
		[DispId(66)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		DateTime GetCCRenewalExpiryDate();

		// Token: 0x0600082C RID: 2092
		[DispId(67)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetVATNumber([MarshalAs(UnmanagedType.BStr)] [In] string bstrVATNumber);

		// Token: 0x0600082D RID: 2093
		[DispId(68)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetCreditCardType([MarshalAs(UnmanagedType.BStr)] [In] string bstrCCCode);

		// Token: 0x0600082E RID: 2094
		[DispId(69)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetCreditCardNumber([MarshalAs(UnmanagedType.BStr)] [In] string bstrCCNumber);

		// Token: 0x0600082F RID: 2095
		[DispId(70)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetCreditCardExpiryYear([In] uint dwCCYear);

		// Token: 0x06000830 RID: 2096
		[DispId(71)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetCreditCardExpiryMonth([In] uint dwCCMonth);

		// Token: 0x06000831 RID: 2097
		[DispId(72)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		uint GetCreditCardCount();

		// Token: 0x06000832 RID: 2098
		[DispId(73)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetCreditCardCode([In] uint dwIndex);

		// Token: 0x06000833 RID: 2099
		[DispId(74)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetCreditCardName([In] uint dwIndex);

		// Token: 0x06000834 RID: 2100
		[DispId(75)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetVATNumber();

		// Token: 0x06000835 RID: 2101
		[DispId(76)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetCreditCardType();

		// Token: 0x06000836 RID: 2102
		[DispId(77)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetCreditCardNumber();

		// Token: 0x06000837 RID: 2103
		[DispId(78)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		uint GetCreditCardExpiryYear();

		// Token: 0x06000838 RID: 2104
		[DispId(79)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		uint GetCreditCardExpiryMonth();

		// Token: 0x06000839 RID: 2105
		[DispId(80)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int GetDisconnectOption();

		// Token: 0x0600083A RID: 2106
		[DispId(81)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetDisconnectOption([In] int bNewVal);

		// Token: 0x0600083B RID: 2107
		[DispId(82)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AsyncProcessHandshakeRequest([In] int bReviseCustInfo);

		// Token: 0x0600083C RID: 2108
		[DispId(83)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AsyncProcessNewLicenseRequest();

		// Token: 0x0600083D RID: 2109
		[DispId(84)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AsyncProcessReissueLicenseRequest();

		// Token: 0x0600083E RID: 2110
		[DispId(85)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AsyncProcessRetailRenewalLicenseRequest();

		// Token: 0x0600083F RID: 2111
		[DispId(86)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AsyncProcessReviseCustInfoRequest();

		// Token: 0x06000840 RID: 2112
		[DispId(87)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AsyncProcessCCRenewalPriceRequest();

		// Token: 0x06000841 RID: 2113
		[DispId(88)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AsyncProcessCCRenewalLicenseRequest();

		// Token: 0x06000842 RID: 2114
		[DispId(90)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		uint GetAsyncProcessReturnCode();

		// Token: 0x06000843 RID: 2115
		[DispId(91)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int IsUpgradeAvailable();

		// Token: 0x06000844 RID: 2116
		[DispId(92)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WantUpgrade([In] int bWantUpgrade);

		// Token: 0x06000845 RID: 2117
		[DispId(93)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AsyncProcessDroppedLicenseRequest();

		// Token: 0x06000846 RID: 2118
		[DispId(94)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GenerateInstallationId();

		// Token: 0x06000847 RID: 2119
		[DispId(95)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		uint DepositConfirmationId([MarshalAs(UnmanagedType.BStr)] [In] string bstrVal);

		// Token: 0x06000848 RID: 2120
		[DispId(96)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int VerifyCheckDigits([MarshalAs(UnmanagedType.BStr)] [In] string bstrCIDIID);

		// Token: 0x06000849 RID: 2121
		[DispId(97)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		DateTime GetCurrentExpiryDate();

		// Token: 0x0600084A RID: 2122
		[DispId(98)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CancelAsyncProcessRequest([In] int bIsLicenseRequest);

		// Token: 0x0600084B RID: 2123
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetCurrencyDescription([In] uint dwCurrencyIndex);

		// Token: 0x0600084C RID: 2124
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		uint GetPriceItemCount();

		// Token: 0x0600084D RID: 2125
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetPriceItemLabel([In] uint dwIndex);

		// Token: 0x0600084E RID: 2126
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetPriceItemValue([In] uint dwCurrencyIndex, [In] uint dwIndex);

		// Token: 0x0600084F RID: 2127
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetInvoiceText();

		// Token: 0x06000850 RID: 2128
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetBackendErrorMsg();

		// Token: 0x06000851 RID: 2129
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		uint GetCurrencyOption();

		// Token: 0x06000852 RID: 2130
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetCurrencyOption([In] uint dwCurrencyOption);

		// Token: 0x06000853 RID: 2131
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetEndOfLifeHtmlText();

		// Token: 0x06000854 RID: 2132
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		uint DisplaySSLCert();
	}
}
