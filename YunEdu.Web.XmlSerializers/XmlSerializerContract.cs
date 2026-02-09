using System;
using System.Collections;
using System.Xml.Serialization;
using YunEdu.Web.cn.entinfo.sdk;
using YunEdu.Web.com.jxteacher.data;
using YunEdu.Web.com.jxteacher.www;
using YunEdu.Web.localhost;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200017D RID: 381
	public class XmlSerializerContract : XmlSerializerImplementation
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x060005EC RID: 1516 RVA: 0x00019028 File Offset: 0x00017228
		public override XmlSerializationReader Reader
		{
			get
			{
				return new XmlSerializationReader1();
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x060005ED RID: 1517 RVA: 0x0001902F File Offset: 0x0001722F
		public override XmlSerializationWriter Writer
		{
			get
			{
				return new XmlSerializationWriter1();
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x060005EE RID: 1518 RVA: 0x00019038 File Offset: 0x00017238
		public override Hashtable ReadMethods
		{
			get
			{
				if (this.readMethods == null)
				{
					Hashtable hashtable = new Hashtable();
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String gxmt(System.String, System.String, System.String, System.String, System.String, System.String, System.String):Response"] = "Read5_gxmtResponse";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String gxmt(System.String, System.String, System.String, System.String, System.String, System.String, System.String):OutHeaders"] = "Read6_gxmtResponseOutHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String fileMT(System.String, System.String, System.String, System.String, Int32, Int32, Int32, System.String):Response"] = "Read7_fileMTResponse";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String fileMT(System.String, System.String, System.String, System.String, Int32, Int32, Int32, System.String):OutHeaders"] = "Read8_fileMTResponseOutHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mmsFileMT(System.String, System.String, System.String, System.String):Response"] = "Read9_mmsFileMTResponse";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mmsFileMT(System.String, System.String, System.String, System.String):OutHeaders"] = "Read10_mmsFileMTResponseOutHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdMmsSend(System.String, System.String, System.String, System.String, System.String, System.String):Response"] = "Read11_mdMmsSendResponse";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdMmsSend(System.String, System.String, System.String, System.String, System.String, System.String):OutHeaders"] = "Read12_mdMmsSendResponseOutHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdMmsSend_ex(System.String, System.String, System.String, System.String, System.String, System.String, System.String):Response"] = "Read13_mdMmsSend_exResponse";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdMmsSend_ex(System.String, System.String, System.String, System.String, System.String, System.String, System.String):OutHeaders"] = "Read14_mdMmsSend_exResponseOutHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdMmsSend_uex(System.String, System.String, System.String, System.String, System.String, System.String, System.String):Response"] = "Read15_mdMmsSend_uexResponse";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdMmsSend_uex(System.String, System.String, System.String, System.String, System.String, System.String, System.String):OutHeaders"] = "Read16_Item";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdMmsSendF(System.String, System.String, System.String, System.String, System.String):Response"] = "Read17_mdMmsSendFResponse";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdMmsSendF(System.String, System.String, System.String, System.String, System.String):OutHeaders"] = "Read18_mdMmsSendFResponseOutHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdAudioSend(System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String):Response"] = "Read19_mdAudioSendResponse";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdAudioSend(System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String):OutHeaders"] = "Read20_mdAudioSendResponseOutHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdFaxSend(System.String, System.String, System.String, System.String, System.String, System.String, System.String):Response"] = "Read21_mdFaxSendResponse";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdFaxSend(System.String, System.String, System.String, System.String, System.String, System.String, System.String):OutHeaders"] = "Read22_mdFaxSendResponseOutHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdMmsReceive(System.String, System.String):Response"] = "Read23_mdMmsReceiveResponse";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdMmsReceive(System.String, System.String):OutHeaders"] = "Read24_mdMmsReceiveResponseOutHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String MongateCsSpSendSmsNew(System.String, System.String, System.String, System.String, Int32, System.String):Response"] = "Read25_MongateCsSpSendSmsNewResponse";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String MongateCsSpSendSmsNew(System.String, System.String, System.String, System.String, Int32, System.String):OutHeaders"] = "Read26_Item";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String[] MongateCsGetSmsExEx(System.String, System.String):Response"] = "Read27_MongateCsGetSmsExExResponse";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String[] MongateCsGetSmsExEx(System.String, System.String):OutHeaders"] = "Read28_Item";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String[] MongateCsGetStatusReportExEx(System.String, System.String):Response"] = "Read29_Item";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String[] MongateCsGetStatusReportExEx(System.String, System.String):OutHeaders"] = "Read30_Item";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String bianliang(System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String):Response"] = "Read31_bianliangResponse";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String bianliang(System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String):OutHeaders"] = "Read32_bianliangResponseOutHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String Register(System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String):Response"] = "Read33_RegisterResponse";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String Register(System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String):OutHeaders"] = "Read34_RegisterResponseOutHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String GetFlag(System.String, System.String):Response"] = "Read35_GetFlagResponse";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String GetFlag(System.String, System.String):OutHeaders"] = "Read36_GetFlagResponseOutHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String SMSTest(System.String, System.String, System.String):Response"] = "Read37_SMSTestResponse";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String SMSTest(System.String, System.String, System.String):OutHeaders"] = "Read38_SMSTestResponseOutHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String TestCode(System.String, System.String, System.String):Response"] = "Read39_TestCodeResponse";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String TestCode(System.String, System.String, System.String):OutHeaders"] = "Read40_TestCodeResponseOutHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:YunEdu.Web.cn.entinfo.sdk.RegistryInfo GetAllInfo(System.String, System.String):Response"] = "Read41_GetAllInfoResponse";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:YunEdu.Web.cn.entinfo.sdk.RegistryInfo GetAllInfo(System.String, System.String):OutHeaders"] = "Read42_GetAllInfoResponseOutHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:YunEdu.Web.cn.entinfo.sdk.RegistryInfo2 GetAllInfo2(System.String, System.String, System.String, System.String):Response"] = "Read43_GetAllInfo2Response";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:YunEdu.Web.cn.entinfo.sdk.RegistryInfo2 GetAllInfo2(System.String, System.String, System.String, System.String):OutHeaders"] = "Read44_GetAllInfo2ResponseOutHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:Double SetGaoDuan(System.String, System.String, System.String):Response"] = "Read45_SetGaoDuanResponse";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:Double SetGaoDuan(System.String, System.String, System.String):OutHeaders"] = "Read46_SetGaoDuanResponseOutHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String GetGaoDuan(System.String, System.String):Response"] = "Read47_GetGaoDuanResponse";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String GetGaoDuan(System.String, System.String):OutHeaders"] = "Read48_GetGaoDuanResponseOutHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mt(System.String, System.String, System.String, System.String, System.String, System.String, System.String):Response"] = "Read49_mtResponse";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mt(System.String, System.String, System.String, System.String, System.String, System.String, System.String):OutHeaders"] = "Read50_mtResponseOutHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdSmsSend(System.String, System.String, System.String, System.String, System.String, System.String, System.String):Response"] = "Read51_mdSmsSendResponse";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdSmsSend(System.String, System.String, System.String, System.String, System.String, System.String, System.String):OutHeaders"] = "Read52_mdSmsSendResponseOutHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdSmsSend_u(System.String, System.String, System.String, System.String, System.String, System.String, System.String):Response"] = "Read53_mdSmsSend_uResponse";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdSmsSend_u(System.String, System.String, System.String, System.String, System.String, System.String, System.String):OutHeaders"] = "Read54_mdSmsSend_uResponseOutHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdSmsSend_DES(System.String, System.String, System.String, System.String, System.String, System.String, System.String):Response"] = "Read55_mdSmsSend_DESResponse";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdSmsSend_DES(System.String, System.String, System.String, System.String, System.String, System.String, System.String):OutHeaders"] = "Read56_Item";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdSmsSend_AES(System.String, System.String, System.String, System.String, System.String, System.String, System.String):Response"] = "Read57_mdSmsSend_AESResponse";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdSmsSend_AES(System.String, System.String, System.String, System.String, System.String, System.String, System.String):OutHeaders"] = "Read58_Item";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdSmsSend_g(System.String, System.String, System.String, System.String, System.String, System.String, System.String):Response"] = "Read59_mdSmsSend_gResponse";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdSmsSend_g(System.String, System.String, System.String, System.String, System.String, System.String, System.String):OutHeaders"] = "Read60_mdSmsSend_gResponseOutHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mo(System.String, System.String):Response"] = "Read61_moResponse";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mo(System.String, System.String):OutHeaders"] = "Read62_moResponseOutHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mo2(System.String, System.String, Int32):Response"] = "Read63_mo2Response";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mo2(System.String, System.String, Int32):OutHeaders"] = "Read64_mo2ResponseOutHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String report(System.String, System.String, Int64):Response"] = "Read65_reportResponse";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String report(System.String, System.String, Int64):OutHeaders"] = "Read66_reportResponseOutHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String report2(System.String, System.String, Int64, System.String):Response"] = "Read67_report2Response";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String report2(System.String, System.String, Int64, System.String):OutHeaders"] = "Read68_report2ResponseOutHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String report2DES(System.String, System.String, Int64, System.String):Response"] = "Read69_report2DESResponse";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String report2DES(System.String, System.String, Int64, System.String):OutHeaders"] = "Read70_report2DESResponseOutHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String msgid(System.String, System.String):Response"] = "Read71_msgidResponse";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String msgid(System.String, System.String):OutHeaders"] = "Read72_msgidResponseOutHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String balance(System.String, System.String):Response"] = "Read73_balanceResponse";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String balance(System.String, System.String):OutHeaders"] = "Read74_balanceResponseOutHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String SendSMS(System.String, System.String, System.String, System.String):Response"] = "Read75_SendSMSResponse";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String SendSMS(System.String, System.String, System.String, System.String):OutHeaders"] = "Read76_SendSMSResponseOutHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String SendSMS_R(System.String, System.String, System.String, System.String, System.String):Response"] = "Read77_SendSMS_RResponse";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String SendSMS_R(System.String, System.String, System.String, System.String, System.String):OutHeaders"] = "Read78_SendSMS_RResponseOutHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String SendSMSEx(System.String, System.String, System.String, System.String, System.String):Response"] = "Read79_SendSMSExResponse";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String SendSMSEx(System.String, System.String, System.String, System.String, System.String):OutHeaders"] = "Read80_SendSMSExResponseOutHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String SendSMSEx_R(System.String, System.String, System.String, System.String, System.String, System.String):Response"] = "Read81_SendSMSEx_RResponse";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String SendSMSEx_R(System.String, System.String, System.String, System.String, System.String, System.String):OutHeaders"] = "Read82_SendSMSEx_RResponseOutHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String UnRegister(System.String, System.String):Response"] = "Read83_UnRegisterResponse";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String UnRegister(System.String, System.String):OutHeaders"] = "Read84_UnRegisterResponseOutHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String ChargUp(System.String, System.String, System.String, System.String):Response"] = "Read85_ChargUpResponse";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String ChargUp(System.String, System.String, System.String, System.String):OutHeaders"] = "Read86_ChargUpResponseOutHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String GetBalance(System.String, System.String):Response"] = "Read87_GetBalanceResponse";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String GetBalance(System.String, System.String):OutHeaders"] = "Read88_GetBalanceResponseOutHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String GetStatus(System.String, System.String):Response"] = "Read89_GetStatusResponse";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String GetStatus(System.String, System.String):OutHeaders"] = "Read90_GetStatusResponseOutHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String GetCode(System.String, System.String):Response"] = "Read91_GetCodeResponse";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String GetCode(System.String, System.String):OutHeaders"] = "Read92_GetCodeResponseOutHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String UDPPwd(System.String, System.String, System.String):Response"] = "Read93_UDPPwdResponse";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String UDPPwd(System.String, System.String, System.String):OutHeaders"] = "Read94_UDPPwdResponseOutHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String UDPSIGN(System.String, System.String, System.String):Response"] = "Read95_UDPSIGNResponse";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String UDPSIGN(System.String, System.String, System.String):OutHeaders"] = "Read96_UDPSIGNResponseOutHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String UDPSIGNEX(System.String, System.String, System.String, System.String, System.String):Response"] = "Read97_UDPSIGNEXResponse";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String UDPSIGNEX(System.String, System.String, System.String, System.String, System.String):OutHeaders"] = "Read98_UDPSIGNEXResponseOutHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:YunEdu.Web.cn.entinfo.sdk.MOBody[] RECSMS(System.String, System.String):Response"] = "Read99_RECSMSResponse";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:YunEdu.Web.cn.entinfo.sdk.MOBody[] RECSMS(System.String, System.String):OutHeaders"] = "Read100_RECSMSResponseOutHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:YunEdu.Web.cn.entinfo.sdk.MOBody[] RECSMSEx(System.String, System.String, System.String):Response"] = "Read101_RECSMSExResponse";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:YunEdu.Web.cn.entinfo.sdk.MOBody[] RECSMSEx(System.String, System.String, System.String):OutHeaders"] = "Read102_RECSMSExResponseOutHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:YunEdu.Web.cn.entinfo.sdk.MOBody[] RECSMS_UTF8(System.String, System.String):Response"] = "Read103_RECSMS_UTF8Response";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:YunEdu.Web.cn.entinfo.sdk.MOBody[] RECSMS_UTF8(System.String, System.String):OutHeaders"] = "Read104_RECSMS_UTF8ResponseOutHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:YunEdu.Web.cn.entinfo.sdk.MOBody[] RECSMSEx_UTF8(System.String, System.String, System.String):Response"] = "Read105_RECSMSEx_UTF8Response";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:YunEdu.Web.cn.entinfo.sdk.MOBody[] RECSMSEx_UTF8(System.String, System.String, System.String):OutHeaders"] = "Read106_Item";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetUserCount(System.String):Response"] = "Read107_GetUserCountResponse";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetUserCount(System.String):OutHeaders"] = "Read108_GetUserCountResponseOutHeaders";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetAuditCount(System.String, System.String):Response"] = "Read109_GetAuditCountResponse";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetAuditCount(System.String, System.String):OutHeaders"] = "Read110_Item";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetAddInfomationCount(System.String, System.String):Response"] = "Read111_GetAddInfomationCountResponse";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetAddInfomationCount(System.String, System.String):OutHeaders"] = "Read112_Item";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetSexCount(System.String, System.String):Response"] = "Read113_GetSexCountResponse";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetSexCount(System.String, System.String):OutHeaders"] = "Read114_GetSexCountResponseOutHeaders";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetAgeCount(System.String, System.String):Response"] = "Read115_GetAgeCountResponse";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetAgeCount(System.String, System.String):OutHeaders"] = "Read116_GetAgeCountResponseOutHeaders";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetSubjectCount(System.String, System.String):Response"] = "Read117_GetSubjectCountResponse";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetSubjectCount(System.String, System.String):OutHeaders"] = "Read118_Item";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetEliteTeaCount(System.String, System.String):Response"] = "Read119_GetEliteTeaCountResponse";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetEliteTeaCount(System.String, System.String):OutHeaders"] = "Read120_Item";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:Int32 CheckTeacher(System.String, System.String):Response"] = "Read121_CheckTeacherResponse";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:Int32 CheckTeacher(System.String, System.String):OutHeaders"] = "Read122_CheckTeacherResponseOutHeaders";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:Boolean CheckIdCard(System.String):Response"] = "Read123_CheckIdCardResponse";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:Boolean CheckIdCard(System.String):OutHeaders"] = "Read124_CheckIdCardResponseOutHeaders";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.Data.DataSet GetStatistics(System.String, System.String):Response"] = "Read125_GetStatisticsResponse";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.Data.DataSet GetStatistics(System.String, System.String):OutHeaders"] = "Read126_Item";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.Data.DataSet GetDataSet(System.String, System.String, System.String):Response"] = "Read127_GetDataSetResponse";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.Data.DataSet GetDataSet(System.String, System.String, System.String):OutHeaders"] = "Read128_GetDataSetResponseOutHeaders";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetUserTransfer(System.String):Response"] = "Read129_GetUserTransferResponse";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetUserTransfer(System.String):OutHeaders"] = "Read130_Item";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.Data.DataSet GetUserInfomation(System.String):Response"] = "Read131_GetUserInfomationResponse";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.Data.DataSet GetUserInfomation(System.String):OutHeaders"] = "Read132_Item";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.Data.DataSet GetTeacherInfomation(System.String):Response"] = "Read133_GetTeacherInfomationResponse";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.Data.DataSet GetTeacherInfomation(System.String):OutHeaders"] = "Read134_Item";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:Void DelUserInfoAndAddToHistory(System.String):Response"] = "Read135_Item";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:Void DelUserInfoAndAddToHistory(System.String):OutHeaders"] = "Read136_Item";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetCountryCounty(System.String):Response"] = "Read137_GetCountryCountyResponse";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetCountryCounty(System.String):OutHeaders"] = "Read138_Item";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.Data.DataSet GetData(System.String, System.String, Int32, Int32, System.String, System.String):Response"] = "Read139_GetDataResponse";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.Data.DataSet GetData(System.String, System.String, Int32, Int32, System.String, System.String):OutHeaders"] = "Read140_GetDataResponseOutHeaders";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:Int32 GetDataCount(System.String, System.String):Response"] = "Read141_GetDataCountResponse";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:Int32 GetDataCount(System.String, System.String):OutHeaders"] = "Read142_GetDataCountResponseOutHeaders";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetUserStatus(System.String):Response"] = "Read143_GetUserStatusResponse";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetUserStatus(System.String):OutHeaders"] = "Read144_Item";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetUserColumnToStr(System.String):Response"] = "Read145_GetUserColumnToStrResponse";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetUserColumnToStr(System.String):OutHeaders"] = "Read146_Item";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetSchoolCount(System.String, Int32, System.String):Response"] = "Read147_GetSchoolCountResponse";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetSchoolCount(System.String, Int32, System.String):OutHeaders"] = "Read148_Item";
					hashtable["YunEdu.Web.com.jxteacher.www.Cms_Site_Users:Int32 CreateSiteUsers(System.String, System.String):Response"] = "Read149_CreateSiteUsersResponse";
					hashtable["YunEdu.Web.com.jxteacher.www.Cms_Site_Users:Int32 CreateSiteUsers(System.String, System.String):OutHeaders"] = "Read150_Item";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.String GetUserCount(System.String):Response"] = "Read151_GetUserCountResponse";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.String GetUserCount(System.String):OutHeaders"] = "Read152_GetUserCountResponseOutHeaders";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.String GetAuditCount(System.String, System.String):Response"] = "Read153_GetAuditCountResponse";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.String GetAuditCount(System.String, System.String):OutHeaders"] = "Read154_Item";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.String GetAddInfomationCount(System.String, System.String):Response"] = "Read155_GetAddInfomationCountResponse";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.String GetAddInfomationCount(System.String, System.String):OutHeaders"] = "Read156_Item";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.String GetSexCount(System.String, System.String):Response"] = "Read157_GetSexCountResponse";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.String GetSexCount(System.String, System.String):OutHeaders"] = "Read158_GetSexCountResponseOutHeaders";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.String GetAgeCount(System.String, System.String):Response"] = "Read159_GetAgeCountResponse";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.String GetAgeCount(System.String, System.String):OutHeaders"] = "Read160_GetAgeCountResponseOutHeaders";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.String GetSubjectCount(System.String, System.String):Response"] = "Read161_GetSubjectCountResponse";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.String GetSubjectCount(System.String, System.String):OutHeaders"] = "Read162_Item";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.String GetEliteTeaCount(System.String, System.String):Response"] = "Read163_GetEliteTeaCountResponse";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.String GetEliteTeaCount(System.String, System.String):OutHeaders"] = "Read164_Item";
					hashtable["YunEdu.Web.localhost.ws_Calculation:Int32 CheckTeacher(System.String, System.String):Response"] = "Read165_CheckTeacherResponse";
					hashtable["YunEdu.Web.localhost.ws_Calculation:Int32 CheckTeacher(System.String, System.String):OutHeaders"] = "Read166_CheckTeacherResponseOutHeaders";
					hashtable["YunEdu.Web.localhost.ws_Calculation:Boolean CheckIdCard(System.String):Response"] = "Read167_CheckIdCardResponse";
					hashtable["YunEdu.Web.localhost.ws_Calculation:Boolean CheckIdCard(System.String):OutHeaders"] = "Read168_CheckIdCardResponseOutHeaders";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.Data.DataSet GetStatistics(System.String, System.String):Response"] = "Read169_GetStatisticsResponse";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.Data.DataSet GetStatistics(System.String, System.String):OutHeaders"] = "Read170_Item";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.Data.DataSet GetDataSet(System.String, System.String, System.String):Response"] = "Read171_GetDataSetResponse";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.Data.DataSet GetDataSet(System.String, System.String, System.String):OutHeaders"] = "Read172_GetDataSetResponseOutHeaders";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.String GetUserTransfer(System.String):Response"] = "Read173_GetUserTransferResponse";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.String GetUserTransfer(System.String):OutHeaders"] = "Read174_Item";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.Data.DataSet GetUserInfomation(System.String):Response"] = "Read175_GetUserInfomationResponse";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.Data.DataSet GetUserInfomation(System.String):OutHeaders"] = "Read176_Item";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.Data.DataSet GetTeacherInfomation(System.String):Response"] = "Read177_GetTeacherInfomationResponse";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.Data.DataSet GetTeacherInfomation(System.String):OutHeaders"] = "Read178_Item";
					hashtable["YunEdu.Web.localhost.ws_Calculation:Void DelUserInfoAndAddToHistory(System.String):Response"] = "Read179_Item";
					hashtable["YunEdu.Web.localhost.ws_Calculation:Void DelUserInfoAndAddToHistory(System.String):OutHeaders"] = "Read180_Item";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.String GetCountryCounty(System.String):Response"] = "Read181_GetCountryCountyResponse";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.String GetCountryCounty(System.String):OutHeaders"] = "Read182_Item";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.Data.DataSet GetData(System.String, System.String, Int32, Int32, System.String, System.String):Response"] = "Read183_GetDataResponse";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.Data.DataSet GetData(System.String, System.String, Int32, Int32, System.String, System.String):OutHeaders"] = "Read184_GetDataResponseOutHeaders";
					hashtable["YunEdu.Web.localhost.ws_Calculation:Int32 GetDataCount(System.String, System.String):Response"] = "Read185_GetDataCountResponse";
					hashtable["YunEdu.Web.localhost.ws_Calculation:Int32 GetDataCount(System.String, System.String):OutHeaders"] = "Read186_GetDataCountResponseOutHeaders";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.String GetUserStatus(System.String):Response"] = "Read187_GetUserStatusResponse";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.String GetUserStatus(System.String):OutHeaders"] = "Read188_Item";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.String GetUserColumnToStr(System.String):Response"] = "Read189_GetUserColumnToStrResponse";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.String GetUserColumnToStr(System.String):OutHeaders"] = "Read190_Item";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.String GetSchoolCount(System.String, Int32, System.String):Response"] = "Read191_GetSchoolCountResponse";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.String GetSchoolCount(System.String, Int32, System.String):OutHeaders"] = "Read192_Item";
					if (this.readMethods == null)
					{
						this.readMethods = hashtable;
					}
				}
				return this.readMethods;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x060005EF RID: 1519 RVA: 0x00019C2C File Offset: 0x00017E2C
		public override Hashtable WriteMethods
		{
			get
			{
				if (this.writeMethods == null)
				{
					Hashtable hashtable = new Hashtable();
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String gxmt(System.String, System.String, System.String, System.String, System.String, System.String, System.String)"] = "Write5_gxmt";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String gxmt(System.String, System.String, System.String, System.String, System.String, System.String, System.String):InHeaders"] = "Write6_gxmtInHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String fileMT(System.String, System.String, System.String, System.String, Int32, Int32, Int32, System.String)"] = "Write7_fileMT";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String fileMT(System.String, System.String, System.String, System.String, Int32, Int32, Int32, System.String):InHeaders"] = "Write8_fileMTInHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mmsFileMT(System.String, System.String, System.String, System.String)"] = "Write9_mmsFileMT";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mmsFileMT(System.String, System.String, System.String, System.String):InHeaders"] = "Write10_mmsFileMTInHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdMmsSend(System.String, System.String, System.String, System.String, System.String, System.String)"] = "Write11_mdMmsSend";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdMmsSend(System.String, System.String, System.String, System.String, System.String, System.String):InHeaders"] = "Write12_mdMmsSendInHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdMmsSend_ex(System.String, System.String, System.String, System.String, System.String, System.String, System.String)"] = "Write13_mdMmsSend_ex";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdMmsSend_ex(System.String, System.String, System.String, System.String, System.String, System.String, System.String):InHeaders"] = "Write14_mdMmsSend_exInHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdMmsSend_uex(System.String, System.String, System.String, System.String, System.String, System.String, System.String)"] = "Write15_mdMmsSend_uex";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdMmsSend_uex(System.String, System.String, System.String, System.String, System.String, System.String, System.String):InHeaders"] = "Write16_mdMmsSend_uexInHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdMmsSendF(System.String, System.String, System.String, System.String, System.String)"] = "Write17_mdMmsSendF";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdMmsSendF(System.String, System.String, System.String, System.String, System.String):InHeaders"] = "Write18_mdMmsSendFInHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdAudioSend(System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String)"] = "Write19_mdAudioSend";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdAudioSend(System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String):InHeaders"] = "Write20_mdAudioSendInHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdFaxSend(System.String, System.String, System.String, System.String, System.String, System.String, System.String)"] = "Write21_mdFaxSend";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdFaxSend(System.String, System.String, System.String, System.String, System.String, System.String, System.String):InHeaders"] = "Write22_mdFaxSendInHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdMmsReceive(System.String, System.String)"] = "Write23_mdMmsReceive";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdMmsReceive(System.String, System.String):InHeaders"] = "Write24_mdMmsReceiveInHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String MongateCsSpSendSmsNew(System.String, System.String, System.String, System.String, Int32, System.String)"] = "Write25_MongateCsSpSendSmsNew";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String MongateCsSpSendSmsNew(System.String, System.String, System.String, System.String, Int32, System.String):InHeaders"] = "Write26_MongateCsSpSendSmsNewInHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String[] MongateCsGetSmsExEx(System.String, System.String)"] = "Write27_MongateCsGetSmsExEx";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String[] MongateCsGetSmsExEx(System.String, System.String):InHeaders"] = "Write28_MongateCsGetSmsExExInHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String[] MongateCsGetStatusReportExEx(System.String, System.String)"] = "Write29_MongateCsGetStatusReportExEx";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String[] MongateCsGetStatusReportExEx(System.String, System.String):InHeaders"] = "Write30_Item";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String bianliang(System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String)"] = "Write31_bianliang";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String bianliang(System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String):InHeaders"] = "Write32_bianliangInHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String Register(System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String)"] = "Write33_Register";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String Register(System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String):InHeaders"] = "Write34_RegisterInHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String GetFlag(System.String, System.String)"] = "Write35_GetFlag";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String GetFlag(System.String, System.String):InHeaders"] = "Write36_GetFlagInHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String SMSTest(System.String, System.String, System.String)"] = "Write37_SMSTest";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String SMSTest(System.String, System.String, System.String):InHeaders"] = "Write38_SMSTestInHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String TestCode(System.String, System.String, System.String)"] = "Write39_TestCode";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String TestCode(System.String, System.String, System.String):InHeaders"] = "Write40_TestCodeInHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:YunEdu.Web.cn.entinfo.sdk.RegistryInfo GetAllInfo(System.String, System.String)"] = "Write41_GetAllInfo";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:YunEdu.Web.cn.entinfo.sdk.RegistryInfo GetAllInfo(System.String, System.String):InHeaders"] = "Write42_GetAllInfoInHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:YunEdu.Web.cn.entinfo.sdk.RegistryInfo2 GetAllInfo2(System.String, System.String, System.String, System.String)"] = "Write43_GetAllInfo2";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:YunEdu.Web.cn.entinfo.sdk.RegistryInfo2 GetAllInfo2(System.String, System.String, System.String, System.String):InHeaders"] = "Write44_GetAllInfo2InHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:Double SetGaoDuan(System.String, System.String, System.String)"] = "Write45_SetGaoDuan";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:Double SetGaoDuan(System.String, System.String, System.String):InHeaders"] = "Write46_SetGaoDuanInHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String GetGaoDuan(System.String, System.String)"] = "Write47_GetGaoDuan";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String GetGaoDuan(System.String, System.String):InHeaders"] = "Write48_GetGaoDuanInHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mt(System.String, System.String, System.String, System.String, System.String, System.String, System.String)"] = "Write49_mt";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mt(System.String, System.String, System.String, System.String, System.String, System.String, System.String):InHeaders"] = "Write50_mtInHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdSmsSend(System.String, System.String, System.String, System.String, System.String, System.String, System.String)"] = "Write51_mdSmsSend";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdSmsSend(System.String, System.String, System.String, System.String, System.String, System.String, System.String):InHeaders"] = "Write52_mdSmsSendInHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdSmsSend_u(System.String, System.String, System.String, System.String, System.String, System.String, System.String)"] = "Write53_mdSmsSend_u";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdSmsSend_u(System.String, System.String, System.String, System.String, System.String, System.String, System.String):InHeaders"] = "Write54_mdSmsSend_uInHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdSmsSend_DES(System.String, System.String, System.String, System.String, System.String, System.String, System.String)"] = "Write55_mdSmsSend_DES";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdSmsSend_DES(System.String, System.String, System.String, System.String, System.String, System.String, System.String):InHeaders"] = "Write56_mdSmsSend_DESInHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdSmsSend_AES(System.String, System.String, System.String, System.String, System.String, System.String, System.String)"] = "Write57_mdSmsSend_AES";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdSmsSend_AES(System.String, System.String, System.String, System.String, System.String, System.String, System.String):InHeaders"] = "Write58_mdSmsSend_AESInHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdSmsSend_g(System.String, System.String, System.String, System.String, System.String, System.String, System.String)"] = "Write59_mdSmsSend_g";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdSmsSend_g(System.String, System.String, System.String, System.String, System.String, System.String, System.String):InHeaders"] = "Write60_mdSmsSend_gInHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mo(System.String, System.String)"] = "Write61_mo";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mo(System.String, System.String):InHeaders"] = "Write62_moInHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mo2(System.String, System.String, Int32)"] = "Write63_mo2";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String mo2(System.String, System.String, Int32):InHeaders"] = "Write64_mo2InHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String report(System.String, System.String, Int64)"] = "Write65_report";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String report(System.String, System.String, Int64):InHeaders"] = "Write66_reportInHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String report2(System.String, System.String, Int64, System.String)"] = "Write67_report2";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String report2(System.String, System.String, Int64, System.String):InHeaders"] = "Write68_report2InHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String report2DES(System.String, System.String, Int64, System.String)"] = "Write69_report2DES";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String report2DES(System.String, System.String, Int64, System.String):InHeaders"] = "Write70_report2DESInHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String msgid(System.String, System.String)"] = "Write71_msgid";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String msgid(System.String, System.String):InHeaders"] = "Write72_msgidInHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String balance(System.String, System.String)"] = "Write73_balance";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String balance(System.String, System.String):InHeaders"] = "Write74_balanceInHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String SendSMS(System.String, System.String, System.String, System.String)"] = "Write75_SendSMS";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String SendSMS(System.String, System.String, System.String, System.String):InHeaders"] = "Write76_SendSMSInHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String SendSMS_R(System.String, System.String, System.String, System.String, System.String)"] = "Write77_SendSMS_R";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String SendSMS_R(System.String, System.String, System.String, System.String, System.String):InHeaders"] = "Write78_SendSMS_RInHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String SendSMSEx(System.String, System.String, System.String, System.String, System.String)"] = "Write79_SendSMSEx";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String SendSMSEx(System.String, System.String, System.String, System.String, System.String):InHeaders"] = "Write80_SendSMSExInHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String SendSMSEx_R(System.String, System.String, System.String, System.String, System.String, System.String)"] = "Write81_SendSMSEx_R";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String SendSMSEx_R(System.String, System.String, System.String, System.String, System.String, System.String):InHeaders"] = "Write82_SendSMSEx_RInHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String UnRegister(System.String, System.String)"] = "Write83_UnRegister";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String UnRegister(System.String, System.String):InHeaders"] = "Write84_UnRegisterInHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String ChargUp(System.String, System.String, System.String, System.String)"] = "Write85_ChargUp";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String ChargUp(System.String, System.String, System.String, System.String):InHeaders"] = "Write86_ChargUpInHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String GetBalance(System.String, System.String)"] = "Write87_GetBalance";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String GetBalance(System.String, System.String):InHeaders"] = "Write88_GetBalanceInHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String GetStatus(System.String, System.String)"] = "Write89_GetStatus";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String GetStatus(System.String, System.String):InHeaders"] = "Write90_GetStatusInHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String GetCode(System.String, System.String)"] = "Write91_GetCode";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String GetCode(System.String, System.String):InHeaders"] = "Write92_GetCodeInHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String UDPPwd(System.String, System.String, System.String)"] = "Write93_UDPPwd";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String UDPPwd(System.String, System.String, System.String):InHeaders"] = "Write94_UDPPwdInHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String UDPSIGN(System.String, System.String, System.String)"] = "Write95_UDPSIGN";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String UDPSIGN(System.String, System.String, System.String):InHeaders"] = "Write96_UDPSIGNInHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String UDPSIGNEX(System.String, System.String, System.String, System.String, System.String)"] = "Write97_UDPSIGNEX";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:System.String UDPSIGNEX(System.String, System.String, System.String, System.String, System.String):InHeaders"] = "Write98_UDPSIGNEXInHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:YunEdu.Web.cn.entinfo.sdk.MOBody[] RECSMS(System.String, System.String)"] = "Write99_RECSMS";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:YunEdu.Web.cn.entinfo.sdk.MOBody[] RECSMS(System.String, System.String):InHeaders"] = "Write100_RECSMSInHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:YunEdu.Web.cn.entinfo.sdk.MOBody[] RECSMSEx(System.String, System.String, System.String)"] = "Write101_RECSMSEx";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:YunEdu.Web.cn.entinfo.sdk.MOBody[] RECSMSEx(System.String, System.String, System.String):InHeaders"] = "Write102_RECSMSExInHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:YunEdu.Web.cn.entinfo.sdk.MOBody[] RECSMS_UTF8(System.String, System.String)"] = "Write103_RECSMS_UTF8";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:YunEdu.Web.cn.entinfo.sdk.MOBody[] RECSMS_UTF8(System.String, System.String):InHeaders"] = "Write104_RECSMS_UTF8InHeaders";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:YunEdu.Web.cn.entinfo.sdk.MOBody[] RECSMSEx_UTF8(System.String, System.String, System.String)"] = "Write105_RECSMSEx_UTF8";
					hashtable["YunEdu.Web.cn.entinfo.sdk.WebService:YunEdu.Web.cn.entinfo.sdk.MOBody[] RECSMSEx_UTF8(System.String, System.String, System.String):InHeaders"] = "Write106_RECSMSEx_UTF8InHeaders";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetUserCount(System.String)"] = "Write107_GetUserCount";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetUserCount(System.String):InHeaders"] = "Write108_GetUserCountInHeaders";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetAuditCount(System.String, System.String)"] = "Write109_GetAuditCount";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetAuditCount(System.String, System.String):InHeaders"] = "Write110_GetAuditCountInHeaders";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetAddInfomationCount(System.String, System.String)"] = "Write111_GetAddInfomationCount";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetAddInfomationCount(System.String, System.String):InHeaders"] = "Write112_GetAddInfomationCountInHeaders";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetSexCount(System.String, System.String)"] = "Write113_GetSexCount";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetSexCount(System.String, System.String):InHeaders"] = "Write114_GetSexCountInHeaders";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetAgeCount(System.String, System.String)"] = "Write115_GetAgeCount";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetAgeCount(System.String, System.String):InHeaders"] = "Write116_GetAgeCountInHeaders";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetSubjectCount(System.String, System.String)"] = "Write117_GetSubjectCount";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetSubjectCount(System.String, System.String):InHeaders"] = "Write118_GetSubjectCountInHeaders";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetEliteTeaCount(System.String, System.String)"] = "Write119_GetEliteTeaCount";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetEliteTeaCount(System.String, System.String):InHeaders"] = "Write120_GetEliteTeaCountInHeaders";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:Int32 CheckTeacher(System.String, System.String)"] = "Write121_CheckTeacher";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:Int32 CheckTeacher(System.String, System.String):InHeaders"] = "Write122_CheckTeacherInHeaders";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:Boolean CheckIdCard(System.String)"] = "Write123_CheckIdCard";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:Boolean CheckIdCard(System.String):InHeaders"] = "Write124_CheckIdCardInHeaders";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.Data.DataSet GetStatistics(System.String, System.String)"] = "Write125_GetStatistics";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.Data.DataSet GetStatistics(System.String, System.String):InHeaders"] = "Write126_GetStatisticsInHeaders";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.Data.DataSet GetDataSet(System.String, System.String, System.String)"] = "Write127_GetDataSet";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.Data.DataSet GetDataSet(System.String, System.String, System.String):InHeaders"] = "Write128_GetDataSetInHeaders";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetUserTransfer(System.String)"] = "Write129_GetUserTransfer";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetUserTransfer(System.String):InHeaders"] = "Write130_GetUserTransferInHeaders";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.Data.DataSet GetUserInfomation(System.String)"] = "Write131_GetUserInfomation";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.Data.DataSet GetUserInfomation(System.String):InHeaders"] = "Write132_GetUserInfomationInHeaders";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.Data.DataSet GetTeacherInfomation(System.String)"] = "Write133_GetTeacherInfomation";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.Data.DataSet GetTeacherInfomation(System.String):InHeaders"] = "Write134_GetTeacherInfomationInHeaders";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:Void DelUserInfoAndAddToHistory(System.String)"] = "Write135_DelUserInfoAndAddToHistory";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:Void DelUserInfoAndAddToHistory(System.String):InHeaders"] = "Write136_Item";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetCountryCounty(System.String)"] = "Write137_GetCountryCounty";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetCountryCounty(System.String):InHeaders"] = "Write138_GetCountryCountyInHeaders";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.Data.DataSet GetData(System.String, System.String, Int32, Int32, System.String, System.String)"] = "Write139_GetData";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.Data.DataSet GetData(System.String, System.String, Int32, Int32, System.String, System.String):InHeaders"] = "Write140_GetDataInHeaders";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:Int32 GetDataCount(System.String, System.String)"] = "Write141_GetDataCount";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:Int32 GetDataCount(System.String, System.String):InHeaders"] = "Write142_GetDataCountInHeaders";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetUserStatus(System.String)"] = "Write143_GetUserStatus";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetUserStatus(System.String):InHeaders"] = "Write144_GetUserStatusInHeaders";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetUserColumnToStr(System.String)"] = "Write145_GetUserColumnToStr";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetUserColumnToStr(System.String):InHeaders"] = "Write146_GetUserColumnToStrInHeaders";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetSchoolCount(System.String, Int32, System.String)"] = "Write147_GetSchoolCount";
					hashtable["YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetSchoolCount(System.String, Int32, System.String):InHeaders"] = "Write148_GetSchoolCountInHeaders";
					hashtable["YunEdu.Web.com.jxteacher.www.Cms_Site_Users:Int32 CreateSiteUsers(System.String, System.String)"] = "Write149_CreateSiteUsers";
					hashtable["YunEdu.Web.com.jxteacher.www.Cms_Site_Users:Int32 CreateSiteUsers(System.String, System.String):InHeaders"] = "Write150_CreateSiteUsersInHeaders";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.String GetUserCount(System.String)"] = "Write151_GetUserCount";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.String GetUserCount(System.String):InHeaders"] = "Write152_GetUserCountInHeaders";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.String GetAuditCount(System.String, System.String)"] = "Write153_GetAuditCount";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.String GetAuditCount(System.String, System.String):InHeaders"] = "Write154_GetAuditCountInHeaders";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.String GetAddInfomationCount(System.String, System.String)"] = "Write155_GetAddInfomationCount";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.String GetAddInfomationCount(System.String, System.String):InHeaders"] = "Write156_GetAddInfomationCountInHeaders";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.String GetSexCount(System.String, System.String)"] = "Write157_GetSexCount";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.String GetSexCount(System.String, System.String):InHeaders"] = "Write158_GetSexCountInHeaders";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.String GetAgeCount(System.String, System.String)"] = "Write159_GetAgeCount";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.String GetAgeCount(System.String, System.String):InHeaders"] = "Write160_GetAgeCountInHeaders";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.String GetSubjectCount(System.String, System.String)"] = "Write161_GetSubjectCount";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.String GetSubjectCount(System.String, System.String):InHeaders"] = "Write162_GetSubjectCountInHeaders";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.String GetEliteTeaCount(System.String, System.String)"] = "Write163_GetEliteTeaCount";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.String GetEliteTeaCount(System.String, System.String):InHeaders"] = "Write164_GetEliteTeaCountInHeaders";
					hashtable["YunEdu.Web.localhost.ws_Calculation:Int32 CheckTeacher(System.String, System.String)"] = "Write165_CheckTeacher";
					hashtable["YunEdu.Web.localhost.ws_Calculation:Int32 CheckTeacher(System.String, System.String):InHeaders"] = "Write166_CheckTeacherInHeaders";
					hashtable["YunEdu.Web.localhost.ws_Calculation:Boolean CheckIdCard(System.String)"] = "Write167_CheckIdCard";
					hashtable["YunEdu.Web.localhost.ws_Calculation:Boolean CheckIdCard(System.String):InHeaders"] = "Write168_CheckIdCardInHeaders";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.Data.DataSet GetStatistics(System.String, System.String)"] = "Write169_GetStatistics";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.Data.DataSet GetStatistics(System.String, System.String):InHeaders"] = "Write170_GetStatisticsInHeaders";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.Data.DataSet GetDataSet(System.String, System.String, System.String)"] = "Write171_GetDataSet";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.Data.DataSet GetDataSet(System.String, System.String, System.String):InHeaders"] = "Write172_GetDataSetInHeaders";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.String GetUserTransfer(System.String)"] = "Write173_GetUserTransfer";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.String GetUserTransfer(System.String):InHeaders"] = "Write174_GetUserTransferInHeaders";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.Data.DataSet GetUserInfomation(System.String)"] = "Write175_GetUserInfomation";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.Data.DataSet GetUserInfomation(System.String):InHeaders"] = "Write176_GetUserInfomationInHeaders";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.Data.DataSet GetTeacherInfomation(System.String)"] = "Write177_GetTeacherInfomation";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.Data.DataSet GetTeacherInfomation(System.String):InHeaders"] = "Write178_GetTeacherInfomationInHeaders";
					hashtable["YunEdu.Web.localhost.ws_Calculation:Void DelUserInfoAndAddToHistory(System.String)"] = "Write179_DelUserInfoAndAddToHistory";
					hashtable["YunEdu.Web.localhost.ws_Calculation:Void DelUserInfoAndAddToHistory(System.String):InHeaders"] = "Write180_Item";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.String GetCountryCounty(System.String)"] = "Write181_GetCountryCounty";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.String GetCountryCounty(System.String):InHeaders"] = "Write182_GetCountryCountyInHeaders";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.Data.DataSet GetData(System.String, System.String, Int32, Int32, System.String, System.String)"] = "Write183_GetData";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.Data.DataSet GetData(System.String, System.String, Int32, Int32, System.String, System.String):InHeaders"] = "Write184_GetDataInHeaders";
					hashtable["YunEdu.Web.localhost.ws_Calculation:Int32 GetDataCount(System.String, System.String)"] = "Write185_GetDataCount";
					hashtable["YunEdu.Web.localhost.ws_Calculation:Int32 GetDataCount(System.String, System.String):InHeaders"] = "Write186_GetDataCountInHeaders";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.String GetUserStatus(System.String)"] = "Write187_GetUserStatus";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.String GetUserStatus(System.String):InHeaders"] = "Write188_GetUserStatusInHeaders";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.String GetUserColumnToStr(System.String)"] = "Write189_GetUserColumnToStr";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.String GetUserColumnToStr(System.String):InHeaders"] = "Write190_GetUserColumnToStrInHeaders";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.String GetSchoolCount(System.String, Int32, System.String)"] = "Write191_GetSchoolCount";
					hashtable["YunEdu.Web.localhost.ws_Calculation:System.String GetSchoolCount(System.String, Int32, System.String):InHeaders"] = "Write192_GetSchoolCountInHeaders";
					if (this.writeMethods == null)
					{
						this.writeMethods = hashtable;
					}
				}
				return this.writeMethods;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x060005F0 RID: 1520 RVA: 0x0001A820 File Offset: 0x00018A20
		public override Hashtable TypedSerializers
		{
			get
			{
				if (this.typedSerializers == null)
				{
					Hashtable hashtable = new Hashtable();
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String GetBalance(System.String, System.String)", new ArrayOfObjectSerializer164());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:Int32 GetDataCount(System.String, System.String)", new ArrayOfObjectSerializer360());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdSmsSend_AES(System.String, System.String, System.String, System.String, System.String, System.String, System.String):Response", new ArrayOfObjectSerializer105());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:YunEdu.Web.cn.entinfo.sdk.RegistryInfo2 GetAllInfo2(System.String, System.String, System.String, System.String):InHeaders", new ArrayOfObjectSerializer78());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String TestCode(System.String, System.String, System.String):Response", new ArrayOfObjectSerializer69());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.String GetSchoolCount(System.String, Int32, System.String):Response", new ArrayOfObjectSerializer373());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mt(System.String, System.String, System.String, System.String, System.String, System.String, System.String)", new ArrayOfObjectSerializer88());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:Void DelUserInfoAndAddToHistory(System.String):Response", new ArrayOfObjectSerializer261());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:YunEdu.Web.cn.entinfo.sdk.RegistryInfo2 GetAllInfo2(System.String, System.String, System.String, System.String)", new ArrayOfObjectSerializer76());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:Boolean CheckIdCard(System.String):Response", new ArrayOfObjectSerializer325());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:Boolean CheckIdCard(System.String)", new ArrayOfObjectSerializer236());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String UDPPwd(System.String, System.String, System.String):Response", new ArrayOfObjectSerializer177());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String SMSTest(System.String, System.String, System.String):InHeaders", new ArrayOfObjectSerializer66());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String GetBalance(System.String, System.String):InHeaders", new ArrayOfObjectSerializer166());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.String GetEliteTeaCount(System.String, System.String):InHeaders", new ArrayOfObjectSerializer318());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mt(System.String, System.String, System.String, System.String, System.String, System.String, System.String):Response", new ArrayOfObjectSerializer89());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String report2(System.String, System.String, Int64, System.String):OutHeaders", new ArrayOfObjectSerializer127());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:Int32 CheckTeacher(System.String, System.String):InHeaders", new ArrayOfObjectSerializer234());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String SendSMSEx_R(System.String, System.String, System.String, System.String, System.String, System.String):InHeaders", new ArrayOfObjectSerializer154());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:YunEdu.Web.cn.entinfo.sdk.MOBody[] RECSMSEx_UTF8(System.String, System.String, System.String)", new ArrayOfObjectSerializer200());
					hashtable.Add("YunEdu.Web.com.jxteacher.www.Cms_Site_Users:Int32 CreateSiteUsers(System.String, System.String):Response", new ArrayOfObjectSerializer289());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String[] MongateCsGetStatusReportExEx(System.String, System.String):Response", new ArrayOfObjectSerializer49());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String SMSTest(System.String, System.String, System.String):OutHeaders", new ArrayOfObjectSerializer67());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String UnRegister(System.String, System.String):InHeaders", new ArrayOfObjectSerializer158());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String UDPSIGNEX(System.String, System.String, System.String, System.String, System.String):OutHeaders", new ArrayOfObjectSerializer187());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String SendSMS_R(System.String, System.String, System.String, System.String, System.String)", new ArrayOfObjectSerializer144());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String gxmt(System.String, System.String, System.String, System.String, System.String, System.String, System.String):InHeaders", new ArrayOfObjectSerializer2());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String fileMT(System.String, System.String, System.String, System.String, Int32, Int32, Int32, System.String):OutHeaders", new ArrayOfObjectSerializer7());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String gxmt(System.String, System.String, System.String, System.String, System.String, System.String, System.String):OutHeaders", new ArrayOfObjectSerializer3());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdSmsSend_u(System.String, System.String, System.String, System.String, System.String, System.String, System.String):OutHeaders", new ArrayOfObjectSerializer99());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.String GetUserStatus(System.String):OutHeaders", new ArrayOfObjectSerializer367());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdSmsSend_u(System.String, System.String, System.String, System.String, System.String, System.String, System.String):InHeaders", new ArrayOfObjectSerializer98());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.Data.DataSet GetStatistics(System.String, System.String):Response", new ArrayOfObjectSerializer329());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdSmsSend_g(System.String, System.String, System.String, System.String, System.String, System.String, System.String):InHeaders", new ArrayOfObjectSerializer110());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String bianliang(System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String)", new ArrayOfObjectSerializer52());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdSmsSend_g(System.String, System.String, System.String, System.String, System.String, System.String, System.String)", new ArrayOfObjectSerializer108());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.Data.DataSet GetDataSet(System.String, System.String, System.String):InHeaders", new ArrayOfObjectSerializer246());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.String GetUserCount(System.String):Response", new ArrayOfObjectSerializer293());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.Data.DataSet GetStatistics(System.String, System.String):Response", new ArrayOfObjectSerializer241());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:Int32 CheckTeacher(System.String, System.String):Response", new ArrayOfObjectSerializer233());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdSmsSend_DES(System.String, System.String, System.String, System.String, System.String, System.String, System.String):InHeaders", new ArrayOfObjectSerializer102());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String[] MongateCsGetStatusReportExEx(System.String, System.String):OutHeaders", new ArrayOfObjectSerializer51());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String GetFlag(System.String, System.String):OutHeaders", new ArrayOfObjectSerializer63());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:Int32 GetDataCount(System.String, System.String)", new ArrayOfObjectSerializer272());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String GetStatus(System.String, System.String)", new ArrayOfObjectSerializer168());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdMmsSend(System.String, System.String, System.String, System.String, System.String, System.String)", new ArrayOfObjectSerializer12());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.String GetUserCount(System.String):InHeaders", new ArrayOfObjectSerializer294());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:YunEdu.Web.cn.entinfo.sdk.MOBody[] RECSMSEx(System.String, System.String, System.String)", new ArrayOfObjectSerializer192());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:YunEdu.Web.cn.entinfo.sdk.MOBody[] RECSMSEx_UTF8(System.String, System.String, System.String):InHeaders", new ArrayOfObjectSerializer202());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdSmsSend_DES(System.String, System.String, System.String, System.String, System.String, System.String, System.String):OutHeaders", new ArrayOfObjectSerializer103());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String TestCode(System.String, System.String, System.String):OutHeaders", new ArrayOfObjectSerializer71());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mo(System.String, System.String):OutHeaders", new ArrayOfObjectSerializer115());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.Data.DataSet GetDataSet(System.String, System.String, System.String):InHeaders", new ArrayOfObjectSerializer334());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String MongateCsSpSendSmsNew(System.String, System.String, System.String, System.String, Int32, System.String)", new ArrayOfObjectSerializer40());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdAudioSend(System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String):InHeaders", new ArrayOfObjectSerializer30());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String UDPSIGN(System.String, System.String, System.String):InHeaders", new ArrayOfObjectSerializer182());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetAuditCount(System.String, System.String):InHeaders", new ArrayOfObjectSerializer210());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.Data.DataSet GetStatistics(System.String, System.String):InHeaders", new ArrayOfObjectSerializer330());
					hashtable.Add("YunEdu.Web.com.jxteacher.www.Cms_Site_Users:Int32 CreateSiteUsers(System.String, System.String)", new ArrayOfObjectSerializer288());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.String GetCountryCounty(System.String):InHeaders", new ArrayOfObjectSerializer354());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String GetStatus(System.String, System.String):Response", new ArrayOfObjectSerializer169());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetSexCount(System.String, System.String):Response", new ArrayOfObjectSerializer217());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String GetFlag(System.String, System.String):Response", new ArrayOfObjectSerializer61());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.Data.DataSet GetData(System.String, System.String, Int32, Int32, System.String, System.String):Response", new ArrayOfObjectSerializer357());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetUserStatus(System.String)", new ArrayOfObjectSerializer276());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.Data.DataSet GetUserInfomation(System.String)", new ArrayOfObjectSerializer252());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetUserStatus(System.String):InHeaders", new ArrayOfObjectSerializer278());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mo2(System.String, System.String, Int32)", new ArrayOfObjectSerializer116());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.Data.DataSet GetUserInfomation(System.String):InHeaders", new ArrayOfObjectSerializer342());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.Data.DataSet GetDataSet(System.String, System.String, System.String):OutHeaders", new ArrayOfObjectSerializer247());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdFaxSend(System.String, System.String, System.String, System.String, System.String, System.String, System.String):Response", new ArrayOfObjectSerializer33());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdSmsSend(System.String, System.String, System.String, System.String, System.String, System.String, System.String):OutHeaders", new ArrayOfObjectSerializer95());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.String GetAgeCount(System.String, System.String):InHeaders", new ArrayOfObjectSerializer310());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetUserColumnToStr(System.String):Response", new ArrayOfObjectSerializer281());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdFaxSend(System.String, System.String, System.String, System.String, System.String, System.String, System.String):InHeaders", new ArrayOfObjectSerializer34());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.String GetEliteTeaCount(System.String, System.String)", new ArrayOfObjectSerializer316());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:Int32 GetDataCount(System.String, System.String):OutHeaders", new ArrayOfObjectSerializer275());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:Double SetGaoDuan(System.String, System.String, System.String):InHeaders", new ArrayOfObjectSerializer82());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String bianliang(System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String):OutHeaders", new ArrayOfObjectSerializer55());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String[] MongateCsGetSmsExEx(System.String, System.String):InHeaders", new ArrayOfObjectSerializer46());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.String GetAuditCount(System.String, System.String):Response", new ArrayOfObjectSerializer297());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetEliteTeaCount(System.String, System.String):OutHeaders", new ArrayOfObjectSerializer231());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetAgeCount(System.String, System.String):Response", new ArrayOfObjectSerializer221());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetSubjectCount(System.String, System.String):OutHeaders", new ArrayOfObjectSerializer227());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:YunEdu.Web.cn.entinfo.sdk.MOBody[] RECSMSEx(System.String, System.String, System.String):OutHeaders", new ArrayOfObjectSerializer195());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:YunEdu.Web.cn.entinfo.sdk.MOBody[] RECSMS(System.String, System.String):InHeaders", new ArrayOfObjectSerializer190());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.String GetUserColumnToStr(System.String)", new ArrayOfObjectSerializer368());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:Void DelUserInfoAndAddToHistory(System.String):InHeaders", new ArrayOfObjectSerializer350());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetSubjectCount(System.String, System.String)", new ArrayOfObjectSerializer224());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.String GetAddInfomationCount(System.String, System.String):InHeaders", new ArrayOfObjectSerializer302());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String report2DES(System.String, System.String, Int64, System.String):InHeaders", new ArrayOfObjectSerializer130());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.Data.DataSet GetTeacherInfomation(System.String):InHeaders", new ArrayOfObjectSerializer346());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String UDPSIGN(System.String, System.String, System.String):OutHeaders", new ArrayOfObjectSerializer183());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetUserTransfer(System.String):OutHeaders", new ArrayOfObjectSerializer251());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdMmsSend(System.String, System.String, System.String, System.String, System.String, System.String):InHeaders", new ArrayOfObjectSerializer14());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String balance(System.String, System.String):OutHeaders", new ArrayOfObjectSerializer139());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdSmsSend_AES(System.String, System.String, System.String, System.String, System.String, System.String, System.String):InHeaders", new ArrayOfObjectSerializer106());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String SendSMS(System.String, System.String, System.String, System.String)", new ArrayOfObjectSerializer140());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:Boolean CheckIdCard(System.String):OutHeaders", new ArrayOfObjectSerializer327());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String SendSMSEx(System.String, System.String, System.String, System.String, System.String):InHeaders", new ArrayOfObjectSerializer150());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.Data.DataSet GetStatistics(System.String, System.String):OutHeaders", new ArrayOfObjectSerializer243());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdMmsReceive(System.String, System.String):OutHeaders", new ArrayOfObjectSerializer39());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String SendSMS(System.String, System.String, System.String, System.String):Response", new ArrayOfObjectSerializer141());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String GetStatus(System.String, System.String):InHeaders", new ArrayOfObjectSerializer170());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.String GetAddInfomationCount(System.String, System.String)", new ArrayOfObjectSerializer300());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdMmsSend(System.String, System.String, System.String, System.String, System.String, System.String):OutHeaders", new ArrayOfObjectSerializer15());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetCountryCounty(System.String):OutHeaders", new ArrayOfObjectSerializer267());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdSmsSend_AES(System.String, System.String, System.String, System.String, System.String, System.String, System.String)", new ArrayOfObjectSerializer104());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String fileMT(System.String, System.String, System.String, System.String, Int32, Int32, Int32, System.String):Response", new ArrayOfObjectSerializer5());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mmsFileMT(System.String, System.String, System.String, System.String):Response", new ArrayOfObjectSerializer9());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String bianliang(System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String):InHeaders", new ArrayOfObjectSerializer54());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetAddInfomationCount(System.String, System.String):InHeaders", new ArrayOfObjectSerializer214());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdSmsSend_DES(System.String, System.String, System.String, System.String, System.String, System.String, System.String):Response", new ArrayOfObjectSerializer101());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:Void DelUserInfoAndAddToHistory(System.String):InHeaders", new ArrayOfObjectSerializer262());
					hashtable.Add("YunEdu.Web.com.jxteacher.www.Cms_Site_Users:Int32 CreateSiteUsers(System.String, System.String):OutHeaders", new ArrayOfObjectSerializer291());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.String GetCountryCounty(System.String)", new ArrayOfObjectSerializer352());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String gxmt(System.String, System.String, System.String, System.String, System.String, System.String, System.String)", new ArrayOfObjectSerializer());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String report2(System.String, System.String, Int64, System.String):InHeaders", new ArrayOfObjectSerializer126());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetSchoolCount(System.String, Int32, System.String)", new ArrayOfObjectSerializer284());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String UDPSIGNEX(System.String, System.String, System.String, System.String, System.String):InHeaders", new ArrayOfObjectSerializer186());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:Int32 GetDataCount(System.String, System.String):InHeaders", new ArrayOfObjectSerializer274());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.Data.DataSet GetUserInfomation(System.String):OutHeaders", new ArrayOfObjectSerializer255());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:Boolean CheckIdCard(System.String)", new ArrayOfObjectSerializer324());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:YunEdu.Web.cn.entinfo.sdk.RegistryInfo2 GetAllInfo2(System.String, System.String, System.String, System.String):OutHeaders", new ArrayOfObjectSerializer79());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetUserCount(System.String):InHeaders", new ArrayOfObjectSerializer206());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String Register(System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String)", new ArrayOfObjectSerializer56());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:YunEdu.Web.cn.entinfo.sdk.MOBody[] RECSMSEx(System.String, System.String, System.String):Response", new ArrayOfObjectSerializer193());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.String GetUserColumnToStr(System.String):Response", new ArrayOfObjectSerializer369());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.Data.DataSet GetUserInfomation(System.String)", new ArrayOfObjectSerializer340());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:Int32 CheckTeacher(System.String, System.String)", new ArrayOfObjectSerializer232());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String UDPPwd(System.String, System.String, System.String)", new ArrayOfObjectSerializer176());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.String GetSexCount(System.String, System.String):InHeaders", new ArrayOfObjectSerializer306());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetAgeCount(System.String, System.String):OutHeaders", new ArrayOfObjectSerializer223());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.Data.DataSet GetDataSet(System.String, System.String, System.String):OutHeaders", new ArrayOfObjectSerializer335());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.String GetAgeCount(System.String, System.String)", new ArrayOfObjectSerializer308());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String report2DES(System.String, System.String, Int64, System.String):Response", new ArrayOfObjectSerializer129());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String SendSMS_R(System.String, System.String, System.String, System.String, System.String):InHeaders", new ArrayOfObjectSerializer146());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String SendSMS(System.String, System.String, System.String, System.String):InHeaders", new ArrayOfObjectSerializer142());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String UDPSIGNEX(System.String, System.String, System.String, System.String, System.String):Response", new ArrayOfObjectSerializer185());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String ChargUp(System.String, System.String, System.String, System.String):Response", new ArrayOfObjectSerializer161());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetCountryCounty(System.String):Response", new ArrayOfObjectSerializer265());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdMmsSend_ex(System.String, System.String, System.String, System.String, System.String, System.String, System.String):Response", new ArrayOfObjectSerializer17());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.String GetCountryCounty(System.String):OutHeaders", new ArrayOfObjectSerializer355());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String GetStatus(System.String, System.String):OutHeaders", new ArrayOfObjectSerializer171());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdMmsSend(System.String, System.String, System.String, System.String, System.String, System.String):Response", new ArrayOfObjectSerializer13());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String fileMT(System.String, System.String, System.String, System.String, Int32, Int32, Int32, System.String)", new ArrayOfObjectSerializer4());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:Int32 GetDataCount(System.String, System.String):Response", new ArrayOfObjectSerializer273());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.String GetUserColumnToStr(System.String):InHeaders", new ArrayOfObjectSerializer370());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.String GetUserCount(System.String)", new ArrayOfObjectSerializer292());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String ChargUp(System.String, System.String, System.String, System.String):InHeaders", new ArrayOfObjectSerializer162());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetAgeCount(System.String, System.String):InHeaders", new ArrayOfObjectSerializer222());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdMmsSend_uex(System.String, System.String, System.String, System.String, System.String, System.String, System.String):InHeaders", new ArrayOfObjectSerializer22());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:Void DelUserInfoAndAddToHistory(System.String)", new ArrayOfObjectSerializer348());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:Boolean CheckIdCard(System.String):Response", new ArrayOfObjectSerializer237());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String[] MongateCsGetSmsExEx(System.String, System.String):OutHeaders", new ArrayOfObjectSerializer47());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:Int32 CheckTeacher(System.String, System.String):OutHeaders", new ArrayOfObjectSerializer323());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String report(System.String, System.String, Int64)", new ArrayOfObjectSerializer120());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.String GetSexCount(System.String, System.String):OutHeaders", new ArrayOfObjectSerializer307());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:YunEdu.Web.cn.entinfo.sdk.RegistryInfo GetAllInfo(System.String, System.String):InHeaders", new ArrayOfObjectSerializer74());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:YunEdu.Web.cn.entinfo.sdk.MOBody[] RECSMSEx_UTF8(System.String, System.String, System.String):Response", new ArrayOfObjectSerializer201());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetUserColumnToStr(System.String)", new ArrayOfObjectSerializer280());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:Int32 CheckTeacher(System.String, System.String)", new ArrayOfObjectSerializer320());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String TestCode(System.String, System.String, System.String)", new ArrayOfObjectSerializer68());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetUserCount(System.String)", new ArrayOfObjectSerializer204());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String report2(System.String, System.String, Int64, System.String):Response", new ArrayOfObjectSerializer125());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.Data.DataSet GetData(System.String, System.String, Int32, Int32, System.String, System.String):Response", new ArrayOfObjectSerializer269());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String GetGaoDuan(System.String, System.String):InHeaders", new ArrayOfObjectSerializer86());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String report2DES(System.String, System.String, Int64, System.String):OutHeaders", new ArrayOfObjectSerializer131());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String SendSMSEx_R(System.String, System.String, System.String, System.String, System.String, System.String)", new ArrayOfObjectSerializer152());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:YunEdu.Web.cn.entinfo.sdk.MOBody[] RECSMS(System.String, System.String):OutHeaders", new ArrayOfObjectSerializer191());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetAuditCount(System.String, System.String):OutHeaders", new ArrayOfObjectSerializer211());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mo(System.String, System.String):Response", new ArrayOfObjectSerializer113());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.Data.DataSet GetTeacherInfomation(System.String):InHeaders", new ArrayOfObjectSerializer258());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdAudioSend(System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String):Response", new ArrayOfObjectSerializer29());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mt(System.String, System.String, System.String, System.String, System.String, System.String, System.String):InHeaders", new ArrayOfObjectSerializer90());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetEliteTeaCount(System.String, System.String):Response", new ArrayOfObjectSerializer229());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String msgid(System.String, System.String):Response", new ArrayOfObjectSerializer133());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.String GetSexCount(System.String, System.String):Response", new ArrayOfObjectSerializer305());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetUserCount(System.String):Response", new ArrayOfObjectSerializer205());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String SendSMSEx_R(System.String, System.String, System.String, System.String, System.String, System.String):Response", new ArrayOfObjectSerializer153());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String report(System.String, System.String, Int64):OutHeaders", new ArrayOfObjectSerializer123());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String ChargUp(System.String, System.String, System.String, System.String):OutHeaders", new ArrayOfObjectSerializer163());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String gxmt(System.String, System.String, System.String, System.String, System.String, System.String, System.String):Response", new ArrayOfObjectSerializer1());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.Data.DataSet GetData(System.String, System.String, Int32, Int32, System.String, System.String):OutHeaders", new ArrayOfObjectSerializer359());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String TestCode(System.String, System.String, System.String):InHeaders", new ArrayOfObjectSerializer70());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.Data.DataSet GetDataSet(System.String, System.String, System.String):Response", new ArrayOfObjectSerializer245());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdFaxSend(System.String, System.String, System.String, System.String, System.String, System.String, System.String):OutHeaders", new ArrayOfObjectSerializer35());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdAudioSend(System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String)", new ArrayOfObjectSerializer28());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String balance(System.String, System.String):InHeaders", new ArrayOfObjectSerializer138());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String Register(System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String):OutHeaders", new ArrayOfObjectSerializer59());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.Data.DataSet GetStatistics(System.String, System.String)", new ArrayOfObjectSerializer240());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:Double SetGaoDuan(System.String, System.String, System.String):OutHeaders", new ArrayOfObjectSerializer83());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.Data.DataSet GetTeacherInfomation(System.String):Response", new ArrayOfObjectSerializer345());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String UDPPwd(System.String, System.String, System.String):InHeaders", new ArrayOfObjectSerializer178());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String report(System.String, System.String, Int64):InHeaders", new ArrayOfObjectSerializer122());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mmsFileMT(System.String, System.String, System.String, System.String)", new ArrayOfObjectSerializer8());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mt(System.String, System.String, System.String, System.String, System.String, System.String, System.String):OutHeaders", new ArrayOfObjectSerializer91());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String GetFlag(System.String, System.String):InHeaders", new ArrayOfObjectSerializer62());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.Data.DataSet GetTeacherInfomation(System.String)", new ArrayOfObjectSerializer256());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.String GetUserTransfer(System.String)", new ArrayOfObjectSerializer336());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String UnRegister(System.String, System.String):Response", new ArrayOfObjectSerializer157());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetUserTransfer(System.String):Response", new ArrayOfObjectSerializer249());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mmsFileMT(System.String, System.String, System.String, System.String):InHeaders", new ArrayOfObjectSerializer10());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetUserCount(System.String):OutHeaders", new ArrayOfObjectSerializer207());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:YunEdu.Web.cn.entinfo.sdk.MOBody[] RECSMS_UTF8(System.String, System.String):Response", new ArrayOfObjectSerializer197());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String SMSTest(System.String, System.String, System.String):Response", new ArrayOfObjectSerializer65());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.Data.DataSet GetStatistics(System.String, System.String)", new ArrayOfObjectSerializer328());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.String GetAuditCount(System.String, System.String):InHeaders", new ArrayOfObjectSerializer298());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetUserColumnToStr(System.String):OutHeaders", new ArrayOfObjectSerializer283());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetEliteTeaCount(System.String, System.String)", new ArrayOfObjectSerializer228());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdSmsSend(System.String, System.String, System.String, System.String, System.String, System.String, System.String):InHeaders", new ArrayOfObjectSerializer94());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdSmsSend_g(System.String, System.String, System.String, System.String, System.String, System.String, System.String):Response", new ArrayOfObjectSerializer109());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdMmsSendF(System.String, System.String, System.String, System.String, System.String):InHeaders", new ArrayOfObjectSerializer26());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdMmsReceive(System.String, System.String)", new ArrayOfObjectSerializer36());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mo(System.String, System.String)", new ArrayOfObjectSerializer112());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdMmsSend_uex(System.String, System.String, System.String, System.String, System.String, System.String, System.String):OutHeaders", new ArrayOfObjectSerializer23());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String bianliang(System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String):Response", new ArrayOfObjectSerializer53());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String MongateCsSpSendSmsNew(System.String, System.String, System.String, System.String, Int32, System.String):InHeaders", new ArrayOfObjectSerializer42());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdMmsSend_ex(System.String, System.String, System.String, System.String, System.String, System.String, System.String):InHeaders", new ArrayOfObjectSerializer18());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String SendSMSEx(System.String, System.String, System.String, System.String, System.String)", new ArrayOfObjectSerializer148());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String GetCode(System.String, System.String):Response", new ArrayOfObjectSerializer173());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdAudioSend(System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String):OutHeaders", new ArrayOfObjectSerializer31());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String SendSMSEx(System.String, System.String, System.String, System.String, System.String):OutHeaders", new ArrayOfObjectSerializer151());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:Int32 GetDataCount(System.String, System.String):InHeaders", new ArrayOfObjectSerializer362());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetSexCount(System.String, System.String):InHeaders", new ArrayOfObjectSerializer218());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String report(System.String, System.String, Int64):Response", new ArrayOfObjectSerializer121());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.Data.DataSet GetData(System.String, System.String, Int32, Int32, System.String, System.String)", new ArrayOfObjectSerializer268());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mo2(System.String, System.String, Int32):InHeaders", new ArrayOfObjectSerializer118());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:Void DelUserInfoAndAddToHistory(System.String)", new ArrayOfObjectSerializer260());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetAddInfomationCount(System.String, System.String):Response", new ArrayOfObjectSerializer213());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:Int32 GetDataCount(System.String, System.String):OutHeaders", new ArrayOfObjectSerializer363());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.Data.DataSet GetStatistics(System.String, System.String):InHeaders", new ArrayOfObjectSerializer242());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.Data.DataSet GetUserInfomation(System.String):OutHeaders", new ArrayOfObjectSerializer343());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.String GetEliteTeaCount(System.String, System.String):Response", new ArrayOfObjectSerializer317());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String[] MongateCsGetSmsExEx(System.String, System.String)", new ArrayOfObjectSerializer44());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:YunEdu.Web.cn.entinfo.sdk.RegistryInfo2 GetAllInfo2(System.String, System.String, System.String, System.String):Response", new ArrayOfObjectSerializer77());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.String GetUserStatus(System.String)", new ArrayOfObjectSerializer364());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:Int32 CheckTeacher(System.String, System.String):InHeaders", new ArrayOfObjectSerializer322());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String msgid(System.String, System.String):OutHeaders", new ArrayOfObjectSerializer135());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String UDPPwd(System.String, System.String, System.String):OutHeaders", new ArrayOfObjectSerializer179());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdMmsReceive(System.String, System.String):InHeaders", new ArrayOfObjectSerializer38());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetSubjectCount(System.String, System.String):Response", new ArrayOfObjectSerializer225());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdMmsReceive(System.String, System.String):Response", new ArrayOfObjectSerializer37());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.String GetUserStatus(System.String):InHeaders", new ArrayOfObjectSerializer366());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String[] MongateCsGetStatusReportExEx(System.String, System.String)", new ArrayOfObjectSerializer48());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.String GetAddInfomationCount(System.String, System.String):OutHeaders", new ArrayOfObjectSerializer303());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String GetGaoDuan(System.String, System.String)", new ArrayOfObjectSerializer84());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetUserColumnToStr(System.String):InHeaders", new ArrayOfObjectSerializer282());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.Data.DataSet GetDataSet(System.String, System.String, System.String)", new ArrayOfObjectSerializer244());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String[] MongateCsGetStatusReportExEx(System.String, System.String):InHeaders", new ArrayOfObjectSerializer50());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:YunEdu.Web.cn.entinfo.sdk.MOBody[] RECSMS_UTF8(System.String, System.String)", new ArrayOfObjectSerializer196());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:Boolean CheckIdCard(System.String):InHeaders", new ArrayOfObjectSerializer238());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String GetCode(System.String, System.String):OutHeaders", new ArrayOfObjectSerializer175());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:YunEdu.Web.cn.entinfo.sdk.MOBody[] RECSMS(System.String, System.String):Response", new ArrayOfObjectSerializer189());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String SendSMSEx_R(System.String, System.String, System.String, System.String, System.String, System.String):OutHeaders", new ArrayOfObjectSerializer155());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String ChargUp(System.String, System.String, System.String, System.String)", new ArrayOfObjectSerializer160());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.String GetSchoolCount(System.String, Int32, System.String)", new ArrayOfObjectSerializer372());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:Double SetGaoDuan(System.String, System.String, System.String)", new ArrayOfObjectSerializer80());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String GetBalance(System.String, System.String):Response", new ArrayOfObjectSerializer165());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetSchoolCount(System.String, Int32, System.String):InHeaders", new ArrayOfObjectSerializer286());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.String GetSexCount(System.String, System.String)", new ArrayOfObjectSerializer304());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetUserTransfer(System.String)", new ArrayOfObjectSerializer248());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:Boolean CheckIdCard(System.String):InHeaders", new ArrayOfObjectSerializer326());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:Void DelUserInfoAndAddToHistory(System.String):Response", new ArrayOfObjectSerializer349());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String GetFlag(System.String, System.String)", new ArrayOfObjectSerializer60());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.String GetUserColumnToStr(System.String):OutHeaders", new ArrayOfObjectSerializer371());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdMmsSendF(System.String, System.String, System.String, System.String, System.String)", new ArrayOfObjectSerializer24());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdSmsSend_g(System.String, System.String, System.String, System.String, System.String, System.String, System.String):OutHeaders", new ArrayOfObjectSerializer111());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetUserStatus(System.String):OutHeaders", new ArrayOfObjectSerializer279());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String UDPSIGN(System.String, System.String, System.String):Response", new ArrayOfObjectSerializer181());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdSmsSend_DES(System.String, System.String, System.String, System.String, System.String, System.String, System.String)", new ArrayOfObjectSerializer100());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:YunEdu.Web.cn.entinfo.sdk.MOBody[] RECSMS(System.String, System.String)", new ArrayOfObjectSerializer188());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetCountryCounty(System.String):InHeaders", new ArrayOfObjectSerializer266());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:YunEdu.Web.cn.entinfo.sdk.MOBody[] RECSMSEx_UTF8(System.String, System.String, System.String):OutHeaders", new ArrayOfObjectSerializer203());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String SendSMS(System.String, System.String, System.String, System.String):OutHeaders", new ArrayOfObjectSerializer143());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.String GetEliteTeaCount(System.String, System.String):OutHeaders", new ArrayOfObjectSerializer319());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:YunEdu.Web.cn.entinfo.sdk.RegistryInfo GetAllInfo(System.String, System.String):Response", new ArrayOfObjectSerializer73());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.Data.DataSet GetTeacherInfomation(System.String):OutHeaders", new ArrayOfObjectSerializer347());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.String GetUserStatus(System.String):Response", new ArrayOfObjectSerializer365());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String UDPSIGNEX(System.String, System.String, System.String, System.String, System.String)", new ArrayOfObjectSerializer184());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:Void DelUserInfoAndAddToHistory(System.String):OutHeaders", new ArrayOfObjectSerializer351());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetAddInfomationCount(System.String, System.String):OutHeaders", new ArrayOfObjectSerializer215());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:Int32 CheckTeacher(System.String, System.String):OutHeaders", new ArrayOfObjectSerializer235());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdSmsSend_u(System.String, System.String, System.String, System.String, System.String, System.String, System.String):Response", new ArrayOfObjectSerializer97());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:YunEdu.Web.cn.entinfo.sdk.MOBody[] RECSMS_UTF8(System.String, System.String):InHeaders", new ArrayOfObjectSerializer198());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:YunEdu.Web.cn.entinfo.sdk.MOBody[] RECSMSEx(System.String, System.String, System.String):InHeaders", new ArrayOfObjectSerializer194());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:YunEdu.Web.cn.entinfo.sdk.RegistryInfo GetAllInfo(System.String, System.String)", new ArrayOfObjectSerializer72());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.Data.DataSet GetDataSet(System.String, System.String, System.String):Response", new ArrayOfObjectSerializer333());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdMmsSend_ex(System.String, System.String, System.String, System.String, System.String, System.String, System.String)", new ArrayOfObjectSerializer16());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetSchoolCount(System.String, Int32, System.String):Response", new ArrayOfObjectSerializer285());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetSchoolCount(System.String, Int32, System.String):OutHeaders", new ArrayOfObjectSerializer287());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String SendSMSEx(System.String, System.String, System.String, System.String, System.String):Response", new ArrayOfObjectSerializer149());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.String GetUserTransfer(System.String):InHeaders", new ArrayOfObjectSerializer338());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.Data.DataSet GetUserInfomation(System.String):InHeaders", new ArrayOfObjectSerializer254());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdSmsSend(System.String, System.String, System.String, System.String, System.String, System.String, System.String):Response", new ArrayOfObjectSerializer93());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String SendSMS_R(System.String, System.String, System.String, System.String, System.String):OutHeaders", new ArrayOfObjectSerializer147());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.String GetSchoolCount(System.String, Int32, System.String):InHeaders", new ArrayOfObjectSerializer374());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String GetCode(System.String, System.String)", new ArrayOfObjectSerializer172());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String msgid(System.String, System.String):InHeaders", new ArrayOfObjectSerializer134());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mo2(System.String, System.String, Int32):Response", new ArrayOfObjectSerializer117());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String UnRegister(System.String, System.String)", new ArrayOfObjectSerializer156());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.Data.DataSet GetDataSet(System.String, System.String, System.String)", new ArrayOfObjectSerializer332());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.Data.DataSet GetData(System.String, System.String, Int32, Int32, System.String, System.String)", new ArrayOfObjectSerializer356());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:Int32 GetDataCount(System.String, System.String):Response", new ArrayOfObjectSerializer361());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String balance(System.String, System.String):Response", new ArrayOfObjectSerializer137());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:Boolean CheckIdCard(System.String):OutHeaders", new ArrayOfObjectSerializer239());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.String GetSubjectCount(System.String, System.String):OutHeaders", new ArrayOfObjectSerializer315());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String SMSTest(System.String, System.String, System.String)", new ArrayOfObjectSerializer64());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String UnRegister(System.String, System.String):OutHeaders", new ArrayOfObjectSerializer159());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.Data.DataSet GetData(System.String, System.String, Int32, Int32, System.String, System.String):InHeaders", new ArrayOfObjectSerializer270());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mmsFileMT(System.String, System.String, System.String, System.String):OutHeaders", new ArrayOfObjectSerializer11());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetAuditCount(System.String, System.String)", new ArrayOfObjectSerializer208());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdSmsSend_AES(System.String, System.String, System.String, System.String, System.String, System.String, System.String):OutHeaders", new ArrayOfObjectSerializer107());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdMmsSendF(System.String, System.String, System.String, System.String, System.String):Response", new ArrayOfObjectSerializer25());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.Data.DataSet GetUserInfomation(System.String):Response", new ArrayOfObjectSerializer253());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.String GetAgeCount(System.String, System.String):Response", new ArrayOfObjectSerializer309());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetAddInfomationCount(System.String, System.String)", new ArrayOfObjectSerializer212());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetAgeCount(System.String, System.String)", new ArrayOfObjectSerializer220());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdFaxSend(System.String, System.String, System.String, System.String, System.String, System.String, System.String)", new ArrayOfObjectSerializer32());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.String GetUserCount(System.String):OutHeaders", new ArrayOfObjectSerializer295());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.String GetAgeCount(System.String, System.String):OutHeaders", new ArrayOfObjectSerializer311());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetUserStatus(System.String):Response", new ArrayOfObjectSerializer277());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.String GetSubjectCount(System.String, System.String):InHeaders", new ArrayOfObjectSerializer314());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:YunEdu.Web.cn.entinfo.sdk.MOBody[] RECSMS_UTF8(System.String, System.String):OutHeaders", new ArrayOfObjectSerializer199());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String fileMT(System.String, System.String, System.String, System.String, Int32, Int32, Int32, System.String):InHeaders", new ArrayOfObjectSerializer6());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetSexCount(System.String, System.String)", new ArrayOfObjectSerializer216());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdMmsSend_uex(System.String, System.String, System.String, System.String, System.String, System.String, System.String):Response", new ArrayOfObjectSerializer21());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mo(System.String, System.String):InHeaders", new ArrayOfObjectSerializer114());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.String GetAuditCount(System.String, System.String):OutHeaders", new ArrayOfObjectSerializer299());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String GetGaoDuan(System.String, System.String):Response", new ArrayOfObjectSerializer85());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String UDPSIGN(System.String, System.String, System.String)", new ArrayOfObjectSerializer180());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdMmsSend_ex(System.String, System.String, System.String, System.String, System.String, System.String, System.String):OutHeaders", new ArrayOfObjectSerializer19());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:YunEdu.Web.cn.entinfo.sdk.RegistryInfo GetAllInfo(System.String, System.String):OutHeaders", new ArrayOfObjectSerializer75());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String report2(System.String, System.String, Int64, System.String)", new ArrayOfObjectSerializer124());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.String GetSubjectCount(System.String, System.String):Response", new ArrayOfObjectSerializer313());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.Data.DataSet GetTeacherInfomation(System.String):Response", new ArrayOfObjectSerializer257());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:Void DelUserInfoAndAddToHistory(System.String):OutHeaders", new ArrayOfObjectSerializer263());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.Data.DataSet GetTeacherInfomation(System.String):OutHeaders", new ArrayOfObjectSerializer259());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetAuditCount(System.String, System.String):Response", new ArrayOfObjectSerializer209());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdMmsSendF(System.String, System.String, System.String, System.String, System.String):OutHeaders", new ArrayOfObjectSerializer27());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:Int32 CheckTeacher(System.String, System.String):Response", new ArrayOfObjectSerializer321());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetSexCount(System.String, System.String):OutHeaders", new ArrayOfObjectSerializer219());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdMmsSend_uex(System.String, System.String, System.String, System.String, System.String, System.String, System.String)", new ArrayOfObjectSerializer20());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetEliteTeaCount(System.String, System.String):InHeaders", new ArrayOfObjectSerializer230());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String report2DES(System.String, System.String, Int64, System.String)", new ArrayOfObjectSerializer128());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String[] MongateCsGetSmsExEx(System.String, System.String):Response", new ArrayOfObjectSerializer45());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.String GetSchoolCount(System.String, Int32, System.String):OutHeaders", new ArrayOfObjectSerializer375());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.String GetCountryCounty(System.String):Response", new ArrayOfObjectSerializer353());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mo2(System.String, System.String, Int32):OutHeaders", new ArrayOfObjectSerializer119());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.Data.DataSet GetStatistics(System.String, System.String):OutHeaders", new ArrayOfObjectSerializer331());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.Data.DataSet GetTeacherInfomation(System.String)", new ArrayOfObjectSerializer344());
					hashtable.Add("YunEdu.Web.com.jxteacher.www.Cms_Site_Users:Int32 CreateSiteUsers(System.String, System.String):InHeaders", new ArrayOfObjectSerializer290());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String MongateCsSpSendSmsNew(System.String, System.String, System.String, System.String, Int32, System.String):OutHeaders", new ArrayOfObjectSerializer43());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.String GetAuditCount(System.String, System.String)", new ArrayOfObjectSerializer296());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.Data.DataSet GetData(System.String, System.String, Int32, Int32, System.String, System.String):InHeaders", new ArrayOfObjectSerializer358());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetSubjectCount(System.String, System.String):InHeaders", new ArrayOfObjectSerializer226());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String msgid(System.String, System.String)", new ArrayOfObjectSerializer132());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetUserTransfer(System.String):InHeaders", new ArrayOfObjectSerializer250());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String GetBalance(System.String, System.String):OutHeaders", new ArrayOfObjectSerializer167());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String Register(System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String):Response", new ArrayOfObjectSerializer57());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.String GetUserTransfer(System.String):Response", new ArrayOfObjectSerializer337());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.Data.DataSet GetUserInfomation(System.String):Response", new ArrayOfObjectSerializer341());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String SendSMS_R(System.String, System.String, System.String, System.String, System.String):Response", new ArrayOfObjectSerializer145());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:Double SetGaoDuan(System.String, System.String, System.String):Response", new ArrayOfObjectSerializer81());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.String GetUserTransfer(System.String):OutHeaders", new ArrayOfObjectSerializer339());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.String GetCountryCounty(System.String)", new ArrayOfObjectSerializer264());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String MongateCsSpSendSmsNew(System.String, System.String, System.String, System.String, Int32, System.String):Response", new ArrayOfObjectSerializer41());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdSmsSend_u(System.String, System.String, System.String, System.String, System.String, System.String, System.String)", new ArrayOfObjectSerializer96());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String GetCode(System.String, System.String):InHeaders", new ArrayOfObjectSerializer174());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String mdSmsSend(System.String, System.String, System.String, System.String, System.String, System.String, System.String)", new ArrayOfObjectSerializer92());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String Register(System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String):InHeaders", new ArrayOfObjectSerializer58());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String GetGaoDuan(System.String, System.String):OutHeaders", new ArrayOfObjectSerializer87());
					hashtable.Add("YunEdu.Web.com.jxteacher.data.ws_Calculation:System.Data.DataSet GetData(System.String, System.String, Int32, Int32, System.String, System.String):OutHeaders", new ArrayOfObjectSerializer271());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.String GetAddInfomationCount(System.String, System.String):Response", new ArrayOfObjectSerializer301());
					hashtable.Add("YunEdu.Web.cn.entinfo.sdk.WebService:System.String balance(System.String, System.String)", new ArrayOfObjectSerializer136());
					hashtable.Add("YunEdu.Web.localhost.ws_Calculation:System.String GetSubjectCount(System.String, System.String)", new ArrayOfObjectSerializer312());
					if (this.typedSerializers == null)
					{
						this.typedSerializers = hashtable;
					}
				}
				return this.typedSerializers;
			}
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x0001BFD4 File Offset: 0x0001A1D4
		public override bool CanSerialize(Type type)
		{
			return type == typeof(WebService) || type == typeof(YunEdu.Web.com.jxteacher.data.ws_Calculation) || type == typeof(Cms_Site_Users) || type == typeof(YunEdu.Web.localhost.ws_Calculation);
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x0001C032 File Offset: 0x0001A232
		public override XmlSerializer GetSerializer(Type type)
		{
			return null;
		}

		// Token: 0x040000B8 RID: 184
		private Hashtable readMethods;

		// Token: 0x040000B9 RID: 185
		private Hashtable writeMethods;

		// Token: 0x040000BA RID: 186
		private Hashtable typedSerializers;
	}
}
