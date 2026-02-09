using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;
using YunEdu.Web.Properties;

namespace YunEdu.Web.cn.entinfo.sdk
{
	// Token: 0x0200024B RID: 587
	[WebServiceBinding(Name = "WebServiceSoap", Namespace = "http://tempuri.org/")]
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	public class WebService : SoapHttpClientProtocol
	{
		// Token: 0x06001129 RID: 4393 RVA: 0x001549A6 File Offset: 0x00152BA6
		public WebService()
		{
			this.Url = Settings.Default.YunEdu_Web_cn_entinfo_sdk_WebService;
			if (this.IsLocalFileSystemWebService(this.Url))
			{
				this.UseDefaultCredentials = true;
				this.useDefaultCredentialsSetExplicitly = false;
				return;
			}
			this.useDefaultCredentialsSetExplicitly = true;
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x0600112A RID: 4394 RVA: 0x001549E2 File Offset: 0x00152BE2
		// (set) Token: 0x0600112B RID: 4395 RVA: 0x001549EA File Offset: 0x00152BEA
		public new string Url
		{
			get
			{
				return base.Url;
			}
			set
			{
				if (this.IsLocalFileSystemWebService(base.Url) && !this.useDefaultCredentialsSetExplicitly && !this.IsLocalFileSystemWebService(value))
				{
					base.UseDefaultCredentials = false;
				}
				base.Url = value;
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x0600112C RID: 4396 RVA: 0x00154A19 File Offset: 0x00152C19
		// (set) Token: 0x0600112D RID: 4397 RVA: 0x00154A21 File Offset: 0x00152C21
		public new bool UseDefaultCredentials
		{
			get
			{
				return base.UseDefaultCredentials;
			}
			set
			{
				base.UseDefaultCredentials = value;
				this.useDefaultCredentialsSetExplicitly = true;
			}
		}

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x0600112E RID: 4398 RVA: 0x00154A34 File Offset: 0x00152C34
		// (remove) Token: 0x0600112F RID: 4399 RVA: 0x00154A6C File Offset: 0x00152C6C
		public event SendSMSCompletedEventHandler SendSMSCompleted;

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06001130 RID: 4400 RVA: 0x00154AA4 File Offset: 0x00152CA4
		// (remove) Token: 0x06001131 RID: 4401 RVA: 0x00154ADC File Offset: 0x00152CDC
		public event SendSMS_RCompletedEventHandler SendSMS_RCompleted;

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06001132 RID: 4402 RVA: 0x00154B14 File Offset: 0x00152D14
		// (remove) Token: 0x06001133 RID: 4403 RVA: 0x00154B4C File Offset: 0x00152D4C
		public event SendSMSExCompletedEventHandler SendSMSExCompleted;

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x06001134 RID: 4404 RVA: 0x00154B84 File Offset: 0x00152D84
		// (remove) Token: 0x06001135 RID: 4405 RVA: 0x00154BBC File Offset: 0x00152DBC
		public event SendSMSEx_RCompletedEventHandler SendSMSEx_RCompleted;

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x06001136 RID: 4406 RVA: 0x00154BF4 File Offset: 0x00152DF4
		// (remove) Token: 0x06001137 RID: 4407 RVA: 0x00154C2C File Offset: 0x00152E2C
		public event UnRegisterCompletedEventHandler UnRegisterCompleted;

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x06001138 RID: 4408 RVA: 0x00154C64 File Offset: 0x00152E64
		// (remove) Token: 0x06001139 RID: 4409 RVA: 0x00154C9C File Offset: 0x00152E9C
		public event ChargUpCompletedEventHandler ChargUpCompleted;

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x0600113A RID: 4410 RVA: 0x00154CD4 File Offset: 0x00152ED4
		// (remove) Token: 0x0600113B RID: 4411 RVA: 0x00154D0C File Offset: 0x00152F0C
		public event GetBalanceCompletedEventHandler GetBalanceCompleted;

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x0600113C RID: 4412 RVA: 0x00154D44 File Offset: 0x00152F44
		// (remove) Token: 0x0600113D RID: 4413 RVA: 0x00154D7C File Offset: 0x00152F7C
		public event GetStatusCompletedEventHandler GetStatusCompleted;

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x0600113E RID: 4414 RVA: 0x00154DB4 File Offset: 0x00152FB4
		// (remove) Token: 0x0600113F RID: 4415 RVA: 0x00154DEC File Offset: 0x00152FEC
		public event GetCodeCompletedEventHandler GetCodeCompleted;

		// Token: 0x1400000F RID: 15
		// (add) Token: 0x06001140 RID: 4416 RVA: 0x00154E24 File Offset: 0x00153024
		// (remove) Token: 0x06001141 RID: 4417 RVA: 0x00154E5C File Offset: 0x0015305C
		public event UDPPwdCompletedEventHandler UDPPwdCompleted;

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x06001142 RID: 4418 RVA: 0x00154E94 File Offset: 0x00153094
		// (remove) Token: 0x06001143 RID: 4419 RVA: 0x00154ECC File Offset: 0x001530CC
		public event UDPSIGNCompletedEventHandler UDPSIGNCompleted;

		// Token: 0x14000011 RID: 17
		// (add) Token: 0x06001144 RID: 4420 RVA: 0x00154F04 File Offset: 0x00153104
		// (remove) Token: 0x06001145 RID: 4421 RVA: 0x00154F3C File Offset: 0x0015313C
		public event UDPSIGNEXCompletedEventHandler UDPSIGNEXCompleted;

		// Token: 0x14000012 RID: 18
		// (add) Token: 0x06001146 RID: 4422 RVA: 0x00154F74 File Offset: 0x00153174
		// (remove) Token: 0x06001147 RID: 4423 RVA: 0x00154FAC File Offset: 0x001531AC
		public event RECSMSCompletedEventHandler RECSMSCompleted;

		// Token: 0x14000013 RID: 19
		// (add) Token: 0x06001148 RID: 4424 RVA: 0x00154FE4 File Offset: 0x001531E4
		// (remove) Token: 0x06001149 RID: 4425 RVA: 0x0015501C File Offset: 0x0015321C
		public event RECSMSExCompletedEventHandler RECSMSExCompleted;

		// Token: 0x14000014 RID: 20
		// (add) Token: 0x0600114A RID: 4426 RVA: 0x00155054 File Offset: 0x00153254
		// (remove) Token: 0x0600114B RID: 4427 RVA: 0x0015508C File Offset: 0x0015328C
		public event RECSMS_UTF8CompletedEventHandler RECSMS_UTF8Completed;

		// Token: 0x14000015 RID: 21
		// (add) Token: 0x0600114C RID: 4428 RVA: 0x001550C4 File Offset: 0x001532C4
		// (remove) Token: 0x0600114D RID: 4429 RVA: 0x001550FC File Offset: 0x001532FC
		public event RECSMSEx_UTF8CompletedEventHandler RECSMSEx_UTF8Completed;

		// Token: 0x14000016 RID: 22
		// (add) Token: 0x0600114E RID: 4430 RVA: 0x00155134 File Offset: 0x00153334
		// (remove) Token: 0x0600114F RID: 4431 RVA: 0x0015516C File Offset: 0x0015336C
		public event RegisterCompletedEventHandler RegisterCompleted;

		// Token: 0x14000017 RID: 23
		// (add) Token: 0x06001150 RID: 4432 RVA: 0x001551A4 File Offset: 0x001533A4
		// (remove) Token: 0x06001151 RID: 4433 RVA: 0x001551DC File Offset: 0x001533DC
		public event GetFlagCompletedEventHandler GetFlagCompleted;

		// Token: 0x14000018 RID: 24
		// (add) Token: 0x06001152 RID: 4434 RVA: 0x00155214 File Offset: 0x00153414
		// (remove) Token: 0x06001153 RID: 4435 RVA: 0x0015524C File Offset: 0x0015344C
		public event SMSTestCompletedEventHandler SMSTestCompleted;

		// Token: 0x14000019 RID: 25
		// (add) Token: 0x06001154 RID: 4436 RVA: 0x00155284 File Offset: 0x00153484
		// (remove) Token: 0x06001155 RID: 4437 RVA: 0x001552BC File Offset: 0x001534BC
		public event TestCodeCompletedEventHandler TestCodeCompleted;

		// Token: 0x1400001A RID: 26
		// (add) Token: 0x06001156 RID: 4438 RVA: 0x001552F4 File Offset: 0x001534F4
		// (remove) Token: 0x06001157 RID: 4439 RVA: 0x0015532C File Offset: 0x0015352C
		public event GetAllInfoCompletedEventHandler GetAllInfoCompleted;

		// Token: 0x1400001B RID: 27
		// (add) Token: 0x06001158 RID: 4440 RVA: 0x00155364 File Offset: 0x00153564
		// (remove) Token: 0x06001159 RID: 4441 RVA: 0x0015539C File Offset: 0x0015359C
		public event GetAllInfo2CompletedEventHandler GetAllInfo2Completed;

		// Token: 0x1400001C RID: 28
		// (add) Token: 0x0600115A RID: 4442 RVA: 0x001553D4 File Offset: 0x001535D4
		// (remove) Token: 0x0600115B RID: 4443 RVA: 0x0015540C File Offset: 0x0015360C
		public event SetGaoDuanCompletedEventHandler SetGaoDuanCompleted;

		// Token: 0x1400001D RID: 29
		// (add) Token: 0x0600115C RID: 4444 RVA: 0x00155444 File Offset: 0x00153644
		// (remove) Token: 0x0600115D RID: 4445 RVA: 0x0015547C File Offset: 0x0015367C
		public event GetGaoDuanCompletedEventHandler GetGaoDuanCompleted;

		// Token: 0x1400001E RID: 30
		// (add) Token: 0x0600115E RID: 4446 RVA: 0x001554B4 File Offset: 0x001536B4
		// (remove) Token: 0x0600115F RID: 4447 RVA: 0x001554EC File Offset: 0x001536EC
		public event mtCompletedEventHandler mtCompleted;

		// Token: 0x1400001F RID: 31
		// (add) Token: 0x06001160 RID: 4448 RVA: 0x00155524 File Offset: 0x00153724
		// (remove) Token: 0x06001161 RID: 4449 RVA: 0x0015555C File Offset: 0x0015375C
		public event mdSmsSendCompletedEventHandler mdSmsSendCompleted;

		// Token: 0x14000020 RID: 32
		// (add) Token: 0x06001162 RID: 4450 RVA: 0x00155594 File Offset: 0x00153794
		// (remove) Token: 0x06001163 RID: 4451 RVA: 0x001555CC File Offset: 0x001537CC
		public event mdSmsSend_uCompletedEventHandler mdSmsSend_uCompleted;

		// Token: 0x14000021 RID: 33
		// (add) Token: 0x06001164 RID: 4452 RVA: 0x00155604 File Offset: 0x00153804
		// (remove) Token: 0x06001165 RID: 4453 RVA: 0x0015563C File Offset: 0x0015383C
		public event mdSmsSend_DESCompletedEventHandler mdSmsSend_DESCompleted;

		// Token: 0x14000022 RID: 34
		// (add) Token: 0x06001166 RID: 4454 RVA: 0x00155674 File Offset: 0x00153874
		// (remove) Token: 0x06001167 RID: 4455 RVA: 0x001556AC File Offset: 0x001538AC
		public event mdSmsSend_AESCompletedEventHandler mdSmsSend_AESCompleted;

		// Token: 0x14000023 RID: 35
		// (add) Token: 0x06001168 RID: 4456 RVA: 0x001556E4 File Offset: 0x001538E4
		// (remove) Token: 0x06001169 RID: 4457 RVA: 0x0015571C File Offset: 0x0015391C
		public event mdSmsSend_gCompletedEventHandler mdSmsSend_gCompleted;

		// Token: 0x14000024 RID: 36
		// (add) Token: 0x0600116A RID: 4458 RVA: 0x00155754 File Offset: 0x00153954
		// (remove) Token: 0x0600116B RID: 4459 RVA: 0x0015578C File Offset: 0x0015398C
		public event moCompletedEventHandler moCompleted;

		// Token: 0x14000025 RID: 37
		// (add) Token: 0x0600116C RID: 4460 RVA: 0x001557C4 File Offset: 0x001539C4
		// (remove) Token: 0x0600116D RID: 4461 RVA: 0x001557FC File Offset: 0x001539FC
		public event mo2CompletedEventHandler mo2Completed;

		// Token: 0x14000026 RID: 38
		// (add) Token: 0x0600116E RID: 4462 RVA: 0x00155834 File Offset: 0x00153A34
		// (remove) Token: 0x0600116F RID: 4463 RVA: 0x0015586C File Offset: 0x00153A6C
		public event reportCompletedEventHandler reportCompleted;

		// Token: 0x14000027 RID: 39
		// (add) Token: 0x06001170 RID: 4464 RVA: 0x001558A4 File Offset: 0x00153AA4
		// (remove) Token: 0x06001171 RID: 4465 RVA: 0x001558DC File Offset: 0x00153ADC
		public event report2CompletedEventHandler report2Completed;

		// Token: 0x14000028 RID: 40
		// (add) Token: 0x06001172 RID: 4466 RVA: 0x00155914 File Offset: 0x00153B14
		// (remove) Token: 0x06001173 RID: 4467 RVA: 0x0015594C File Offset: 0x00153B4C
		public event report2DESCompletedEventHandler report2DESCompleted;

		// Token: 0x14000029 RID: 41
		// (add) Token: 0x06001174 RID: 4468 RVA: 0x00155984 File Offset: 0x00153B84
		// (remove) Token: 0x06001175 RID: 4469 RVA: 0x001559BC File Offset: 0x00153BBC
		public event msgidCompletedEventHandler msgidCompleted;

		// Token: 0x1400002A RID: 42
		// (add) Token: 0x06001176 RID: 4470 RVA: 0x001559F4 File Offset: 0x00153BF4
		// (remove) Token: 0x06001177 RID: 4471 RVA: 0x00155A2C File Offset: 0x00153C2C
		public event balanceCompletedEventHandler balanceCompleted;

		// Token: 0x1400002B RID: 43
		// (add) Token: 0x06001178 RID: 4472 RVA: 0x00155A64 File Offset: 0x00153C64
		// (remove) Token: 0x06001179 RID: 4473 RVA: 0x00155A9C File Offset: 0x00153C9C
		public event gxmtCompletedEventHandler gxmtCompleted;

		// Token: 0x1400002C RID: 44
		// (add) Token: 0x0600117A RID: 4474 RVA: 0x00155AD4 File Offset: 0x00153CD4
		// (remove) Token: 0x0600117B RID: 4475 RVA: 0x00155B0C File Offset: 0x00153D0C
		public event fileMTCompletedEventHandler fileMTCompleted;

		// Token: 0x1400002D RID: 45
		// (add) Token: 0x0600117C RID: 4476 RVA: 0x00155B44 File Offset: 0x00153D44
		// (remove) Token: 0x0600117D RID: 4477 RVA: 0x00155B7C File Offset: 0x00153D7C
		public event mmsFileMTCompletedEventHandler mmsFileMTCompleted;

		// Token: 0x1400002E RID: 46
		// (add) Token: 0x0600117E RID: 4478 RVA: 0x00155BB4 File Offset: 0x00153DB4
		// (remove) Token: 0x0600117F RID: 4479 RVA: 0x00155BEC File Offset: 0x00153DEC
		public event mdMmsSendCompletedEventHandler mdMmsSendCompleted;

		// Token: 0x1400002F RID: 47
		// (add) Token: 0x06001180 RID: 4480 RVA: 0x00155C24 File Offset: 0x00153E24
		// (remove) Token: 0x06001181 RID: 4481 RVA: 0x00155C5C File Offset: 0x00153E5C
		public event mdMmsSend_exCompletedEventHandler mdMmsSend_exCompleted;

		// Token: 0x14000030 RID: 48
		// (add) Token: 0x06001182 RID: 4482 RVA: 0x00155C94 File Offset: 0x00153E94
		// (remove) Token: 0x06001183 RID: 4483 RVA: 0x00155CCC File Offset: 0x00153ECC
		public event mdMmsSend_uexCompletedEventHandler mdMmsSend_uexCompleted;

		// Token: 0x14000031 RID: 49
		// (add) Token: 0x06001184 RID: 4484 RVA: 0x00155D04 File Offset: 0x00153F04
		// (remove) Token: 0x06001185 RID: 4485 RVA: 0x00155D3C File Offset: 0x00153F3C
		public event mdMmsSendFCompletedEventHandler mdMmsSendFCompleted;

		// Token: 0x14000032 RID: 50
		// (add) Token: 0x06001186 RID: 4486 RVA: 0x00155D74 File Offset: 0x00153F74
		// (remove) Token: 0x06001187 RID: 4487 RVA: 0x00155DAC File Offset: 0x00153FAC
		public event mdAudioSendCompletedEventHandler mdAudioSendCompleted;

		// Token: 0x14000033 RID: 51
		// (add) Token: 0x06001188 RID: 4488 RVA: 0x00155DE4 File Offset: 0x00153FE4
		// (remove) Token: 0x06001189 RID: 4489 RVA: 0x00155E1C File Offset: 0x0015401C
		public event mdFaxSendCompletedEventHandler mdFaxSendCompleted;

		// Token: 0x14000034 RID: 52
		// (add) Token: 0x0600118A RID: 4490 RVA: 0x00155E54 File Offset: 0x00154054
		// (remove) Token: 0x0600118B RID: 4491 RVA: 0x00155E8C File Offset: 0x0015408C
		public event mdMmsReceiveCompletedEventHandler mdMmsReceiveCompleted;

		// Token: 0x14000035 RID: 53
		// (add) Token: 0x0600118C RID: 4492 RVA: 0x00155EC4 File Offset: 0x001540C4
		// (remove) Token: 0x0600118D RID: 4493 RVA: 0x00155EFC File Offset: 0x001540FC
		public event MongateCsSpSendSmsNewCompletedEventHandler MongateCsSpSendSmsNewCompleted;

		// Token: 0x14000036 RID: 54
		// (add) Token: 0x0600118E RID: 4494 RVA: 0x00155F34 File Offset: 0x00154134
		// (remove) Token: 0x0600118F RID: 4495 RVA: 0x00155F6C File Offset: 0x0015416C
		public event MongateCsGetSmsExExCompletedEventHandler MongateCsGetSmsExExCompleted;

		// Token: 0x14000037 RID: 55
		// (add) Token: 0x06001190 RID: 4496 RVA: 0x00155FA4 File Offset: 0x001541A4
		// (remove) Token: 0x06001191 RID: 4497 RVA: 0x00155FDC File Offset: 0x001541DC
		public event MongateCsGetStatusReportExExCompletedEventHandler MongateCsGetStatusReportExExCompleted;

		// Token: 0x14000038 RID: 56
		// (add) Token: 0x06001192 RID: 4498 RVA: 0x00156014 File Offset: 0x00154214
		// (remove) Token: 0x06001193 RID: 4499 RVA: 0x0015604C File Offset: 0x0015424C
		public event bianliangCompletedEventHandler bianliangCompleted;

		// Token: 0x06001194 RID: 4500 RVA: 0x00156084 File Offset: 0x00154284
		[SoapDocumentMethod("http://tempuri.org/SendSMS", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string SendSMS(string sn, string pwd, string mobile, string content)
		{
			object[] array = base.Invoke("SendSMS", new object[]
			{
				sn,
				pwd,
				mobile,
				content
			});
			return (string)array[0];
		}

		// Token: 0x06001195 RID: 4501 RVA: 0x001560BE File Offset: 0x001542BE
		public void SendSMSAsync(string sn, string pwd, string mobile, string content)
		{
			this.SendSMSAsync(sn, pwd, mobile, content, null);
		}

		// Token: 0x06001196 RID: 4502 RVA: 0x001560CC File Offset: 0x001542CC
		public void SendSMSAsync(string sn, string pwd, string mobile, string content, object userState)
		{
			if (this.SendSMSOperationCompleted == null)
			{
				this.SendSMSOperationCompleted = new SendOrPostCallback(this.OnSendSMSOperationCompleted);
			}
			base.InvokeAsync("SendSMS", new object[]
			{
				sn,
				pwd,
				mobile,
				content
			}, this.SendSMSOperationCompleted, userState);
		}

		// Token: 0x06001197 RID: 4503 RVA: 0x00156120 File Offset: 0x00154320
		private void OnSendSMSOperationCompleted(object arg)
		{
			if (this.SendSMSCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.SendSMSCompleted(this, new SendSMSCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06001198 RID: 4504 RVA: 0x00156168 File Offset: 0x00154368
		[SoapDocumentMethod("http://tempuri.org/SendSMS_R", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string SendSMS_R(string sn, string pwd, string mobile, string content, string rrid)
		{
			object[] array = base.Invoke("SendSMS_R", new object[]
			{
				sn,
				pwd,
				mobile,
				content,
				rrid
			});
			return (string)array[0];
		}

		// Token: 0x06001199 RID: 4505 RVA: 0x001561A7 File Offset: 0x001543A7
		public void SendSMS_RAsync(string sn, string pwd, string mobile, string content, string rrid)
		{
			this.SendSMS_RAsync(sn, pwd, mobile, content, rrid, null);
		}

		// Token: 0x0600119A RID: 4506 RVA: 0x001561B8 File Offset: 0x001543B8
		public void SendSMS_RAsync(string sn, string pwd, string mobile, string content, string rrid, object userState)
		{
			if (this.SendSMS_ROperationCompleted == null)
			{
				this.SendSMS_ROperationCompleted = new SendOrPostCallback(this.OnSendSMS_ROperationCompleted);
			}
			base.InvokeAsync("SendSMS_R", new object[]
			{
				sn,
				pwd,
				mobile,
				content,
				rrid
			}, this.SendSMS_ROperationCompleted, userState);
		}

		// Token: 0x0600119B RID: 4507 RVA: 0x00156210 File Offset: 0x00154410
		private void OnSendSMS_ROperationCompleted(object arg)
		{
			if (this.SendSMS_RCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.SendSMS_RCompleted(this, new SendSMS_RCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x0600119C RID: 4508 RVA: 0x00156258 File Offset: 0x00154458
		[SoapDocumentMethod("http://tempuri.org/SendSMSEx", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string SendSMSEx(string sn, string pwd, string mobile, string content, string subcode)
		{
			object[] array = base.Invoke("SendSMSEx", new object[]
			{
				sn,
				pwd,
				mobile,
				content,
				subcode
			});
			return (string)array[0];
		}

		// Token: 0x0600119D RID: 4509 RVA: 0x00156297 File Offset: 0x00154497
		public void SendSMSExAsync(string sn, string pwd, string mobile, string content, string subcode)
		{
			this.SendSMSExAsync(sn, pwd, mobile, content, subcode, null);
		}

		// Token: 0x0600119E RID: 4510 RVA: 0x001562A8 File Offset: 0x001544A8
		public void SendSMSExAsync(string sn, string pwd, string mobile, string content, string subcode, object userState)
		{
			if (this.SendSMSExOperationCompleted == null)
			{
				this.SendSMSExOperationCompleted = new SendOrPostCallback(this.OnSendSMSExOperationCompleted);
			}
			base.InvokeAsync("SendSMSEx", new object[]
			{
				sn,
				pwd,
				mobile,
				content,
				subcode
			}, this.SendSMSExOperationCompleted, userState);
		}

		// Token: 0x0600119F RID: 4511 RVA: 0x00156300 File Offset: 0x00154500
		private void OnSendSMSExOperationCompleted(object arg)
		{
			if (this.SendSMSExCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.SendSMSExCompleted(this, new SendSMSExCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x060011A0 RID: 4512 RVA: 0x00156348 File Offset: 0x00154548
		[SoapDocumentMethod("http://tempuri.org/SendSMSEx_R", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string SendSMSEx_R(string sn, string pwd, string mobile, string content, string subcode, string rrid)
		{
			object[] array = base.Invoke("SendSMSEx_R", new object[]
			{
				sn,
				pwd,
				mobile,
				content,
				subcode,
				rrid
			});
			return (string)array[0];
		}

		// Token: 0x060011A1 RID: 4513 RVA: 0x0015638C File Offset: 0x0015458C
		public void SendSMSEx_RAsync(string sn, string pwd, string mobile, string content, string subcode, string rrid)
		{
			this.SendSMSEx_RAsync(sn, pwd, mobile, content, subcode, rrid, null);
		}

		// Token: 0x060011A2 RID: 4514 RVA: 0x001563A0 File Offset: 0x001545A0
		public void SendSMSEx_RAsync(string sn, string pwd, string mobile, string content, string subcode, string rrid, object userState)
		{
			if (this.SendSMSEx_ROperationCompleted == null)
			{
				this.SendSMSEx_ROperationCompleted = new SendOrPostCallback(this.OnSendSMSEx_ROperationCompleted);
			}
			base.InvokeAsync("SendSMSEx_R", new object[]
			{
				sn,
				pwd,
				mobile,
				content,
				subcode,
				rrid
			}, this.SendSMSEx_ROperationCompleted, userState);
		}

		// Token: 0x060011A3 RID: 4515 RVA: 0x00156400 File Offset: 0x00154600
		private void OnSendSMSEx_ROperationCompleted(object arg)
		{
			if (this.SendSMSEx_RCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.SendSMSEx_RCompleted(this, new SendSMSEx_RCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x060011A4 RID: 4516 RVA: 0x00156448 File Offset: 0x00154648
		[SoapDocumentMethod("http://tempuri.org/UnRegister", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string UnRegister(string sn, string pwd)
		{
			object[] array = base.Invoke("UnRegister", new object[]
			{
				sn,
				pwd
			});
			return (string)array[0];
		}

		// Token: 0x060011A5 RID: 4517 RVA: 0x00156479 File Offset: 0x00154679
		public void UnRegisterAsync(string sn, string pwd)
		{
			this.UnRegisterAsync(sn, pwd, null);
		}

		// Token: 0x060011A6 RID: 4518 RVA: 0x00156484 File Offset: 0x00154684
		public void UnRegisterAsync(string sn, string pwd, object userState)
		{
			if (this.UnRegisterOperationCompleted == null)
			{
				this.UnRegisterOperationCompleted = new SendOrPostCallback(this.OnUnRegisterOperationCompleted);
			}
			base.InvokeAsync("UnRegister", new object[]
			{
				sn,
				pwd
			}, this.UnRegisterOperationCompleted, userState);
		}

		// Token: 0x060011A7 RID: 4519 RVA: 0x001564D0 File Offset: 0x001546D0
		private void OnUnRegisterOperationCompleted(object arg)
		{
			if (this.UnRegisterCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.UnRegisterCompleted(this, new UnRegisterCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x060011A8 RID: 4520 RVA: 0x00156518 File Offset: 0x00154718
		[SoapDocumentMethod("http://tempuri.org/ChargUp", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string ChargUp(string sn, string pwd, string cardno, string cardpwd)
		{
			object[] array = base.Invoke("ChargUp", new object[]
			{
				sn,
				pwd,
				cardno,
				cardpwd
			});
			return (string)array[0];
		}

		// Token: 0x060011A9 RID: 4521 RVA: 0x00156552 File Offset: 0x00154752
		public void ChargUpAsync(string sn, string pwd, string cardno, string cardpwd)
		{
			this.ChargUpAsync(sn, pwd, cardno, cardpwd, null);
		}

		// Token: 0x060011AA RID: 4522 RVA: 0x00156560 File Offset: 0x00154760
		public void ChargUpAsync(string sn, string pwd, string cardno, string cardpwd, object userState)
		{
			if (this.ChargUpOperationCompleted == null)
			{
				this.ChargUpOperationCompleted = new SendOrPostCallback(this.OnChargUpOperationCompleted);
			}
			base.InvokeAsync("ChargUp", new object[]
			{
				sn,
				pwd,
				cardno,
				cardpwd
			}, this.ChargUpOperationCompleted, userState);
		}

		// Token: 0x060011AB RID: 4523 RVA: 0x001565B4 File Offset: 0x001547B4
		private void OnChargUpOperationCompleted(object arg)
		{
			if (this.ChargUpCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.ChargUpCompleted(this, new ChargUpCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x060011AC RID: 4524 RVA: 0x001565FC File Offset: 0x001547FC
		[SoapDocumentMethod("http://tempuri.org/GetBalance", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string GetBalance(string sn, string pwd)
		{
			object[] array = base.Invoke("GetBalance", new object[]
			{
				sn,
				pwd
			});
			return (string)array[0];
		}

		// Token: 0x060011AD RID: 4525 RVA: 0x0015662D File Offset: 0x0015482D
		public void GetBalanceAsync(string sn, string pwd)
		{
			this.GetBalanceAsync(sn, pwd, null);
		}

		// Token: 0x060011AE RID: 4526 RVA: 0x00156638 File Offset: 0x00154838
		public void GetBalanceAsync(string sn, string pwd, object userState)
		{
			if (this.GetBalanceOperationCompleted == null)
			{
				this.GetBalanceOperationCompleted = new SendOrPostCallback(this.OnGetBalanceOperationCompleted);
			}
			base.InvokeAsync("GetBalance", new object[]
			{
				sn,
				pwd
			}, this.GetBalanceOperationCompleted, userState);
		}

		// Token: 0x060011AF RID: 4527 RVA: 0x00156684 File Offset: 0x00154884
		private void OnGetBalanceOperationCompleted(object arg)
		{
			if (this.GetBalanceCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetBalanceCompleted(this, new GetBalanceCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x060011B0 RID: 4528 RVA: 0x001566CC File Offset: 0x001548CC
		[SoapDocumentMethod("http://tempuri.org/GetStatus", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string GetStatus(string sn, string pwd)
		{
			object[] array = base.Invoke("GetStatus", new object[]
			{
				sn,
				pwd
			});
			return (string)array[0];
		}

		// Token: 0x060011B1 RID: 4529 RVA: 0x001566FD File Offset: 0x001548FD
		public void GetStatusAsync(string sn, string pwd)
		{
			this.GetStatusAsync(sn, pwd, null);
		}

		// Token: 0x060011B2 RID: 4530 RVA: 0x00156708 File Offset: 0x00154908
		public void GetStatusAsync(string sn, string pwd, object userState)
		{
			if (this.GetStatusOperationCompleted == null)
			{
				this.GetStatusOperationCompleted = new SendOrPostCallback(this.OnGetStatusOperationCompleted);
			}
			base.InvokeAsync("GetStatus", new object[]
			{
				sn,
				pwd
			}, this.GetStatusOperationCompleted, userState);
		}

		// Token: 0x060011B3 RID: 4531 RVA: 0x00156754 File Offset: 0x00154954
		private void OnGetStatusOperationCompleted(object arg)
		{
			if (this.GetStatusCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetStatusCompleted(this, new GetStatusCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x060011B4 RID: 4532 RVA: 0x0015679C File Offset: 0x0015499C
		[SoapDocumentMethod("http://tempuri.org/GetCode", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string GetCode(string sn, string pwd)
		{
			object[] array = base.Invoke("GetCode", new object[]
			{
				sn,
				pwd
			});
			return (string)array[0];
		}

		// Token: 0x060011B5 RID: 4533 RVA: 0x001567CD File Offset: 0x001549CD
		public void GetCodeAsync(string sn, string pwd)
		{
			this.GetCodeAsync(sn, pwd, null);
		}

		// Token: 0x060011B6 RID: 4534 RVA: 0x001567D8 File Offset: 0x001549D8
		public void GetCodeAsync(string sn, string pwd, object userState)
		{
			if (this.GetCodeOperationCompleted == null)
			{
				this.GetCodeOperationCompleted = new SendOrPostCallback(this.OnGetCodeOperationCompleted);
			}
			base.InvokeAsync("GetCode", new object[]
			{
				sn,
				pwd
			}, this.GetCodeOperationCompleted, userState);
		}

		// Token: 0x060011B7 RID: 4535 RVA: 0x00156824 File Offset: 0x00154A24
		private void OnGetCodeOperationCompleted(object arg)
		{
			if (this.GetCodeCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetCodeCompleted(this, new GetCodeCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x060011B8 RID: 4536 RVA: 0x0015686C File Offset: 0x00154A6C
		[SoapDocumentMethod("http://tempuri.org/UDPPwd", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string UDPPwd(string sn, string pwd, string newpwd)
		{
			object[] array = base.Invoke("UDPPwd", new object[]
			{
				sn,
				pwd,
				newpwd
			});
			return (string)array[0];
		}

		// Token: 0x060011B9 RID: 4537 RVA: 0x001568A1 File Offset: 0x00154AA1
		public void UDPPwdAsync(string sn, string pwd, string newpwd)
		{
			this.UDPPwdAsync(sn, pwd, newpwd, null);
		}

		// Token: 0x060011BA RID: 4538 RVA: 0x001568B0 File Offset: 0x00154AB0
		public void UDPPwdAsync(string sn, string pwd, string newpwd, object userState)
		{
			if (this.UDPPwdOperationCompleted == null)
			{
				this.UDPPwdOperationCompleted = new SendOrPostCallback(this.OnUDPPwdOperationCompleted);
			}
			base.InvokeAsync("UDPPwd", new object[]
			{
				sn,
				pwd,
				newpwd
			}, this.UDPPwdOperationCompleted, userState);
		}

		// Token: 0x060011BB RID: 4539 RVA: 0x00156900 File Offset: 0x00154B00
		private void OnUDPPwdOperationCompleted(object arg)
		{
			if (this.UDPPwdCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.UDPPwdCompleted(this, new UDPPwdCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x060011BC RID: 4540 RVA: 0x00156948 File Offset: 0x00154B48
		[SoapDocumentMethod("http://tempuri.org/UDPSIGN", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string UDPSIGN(string sn, string pwd, string sign)
		{
			object[] array = base.Invoke("UDPSIGN", new object[]
			{
				sn,
				pwd,
				sign
			});
			return (string)array[0];
		}

		// Token: 0x060011BD RID: 4541 RVA: 0x0015697D File Offset: 0x00154B7D
		public void UDPSIGNAsync(string sn, string pwd, string sign)
		{
			this.UDPSIGNAsync(sn, pwd, sign, null);
		}

		// Token: 0x060011BE RID: 4542 RVA: 0x0015698C File Offset: 0x00154B8C
		public void UDPSIGNAsync(string sn, string pwd, string sign, object userState)
		{
			if (this.UDPSIGNOperationCompleted == null)
			{
				this.UDPSIGNOperationCompleted = new SendOrPostCallback(this.OnUDPSIGNOperationCompleted);
			}
			base.InvokeAsync("UDPSIGN", new object[]
			{
				sn,
				pwd,
				sign
			}, this.UDPSIGNOperationCompleted, userState);
		}

		// Token: 0x060011BF RID: 4543 RVA: 0x001569DC File Offset: 0x00154BDC
		private void OnUDPSIGNOperationCompleted(object arg)
		{
			if (this.UDPSIGNCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.UDPSIGNCompleted(this, new UDPSIGNCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x060011C0 RID: 4544 RVA: 0x00156A24 File Offset: 0x00154C24
		[SoapDocumentMethod("http://tempuri.org/UDPSIGNEX", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string UDPSIGNEX(string sn, string pwd, string subcode, string sign, string comName)
		{
			object[] array = base.Invoke("UDPSIGNEX", new object[]
			{
				sn,
				pwd,
				subcode,
				sign,
				comName
			});
			return (string)array[0];
		}

		// Token: 0x060011C1 RID: 4545 RVA: 0x00156A63 File Offset: 0x00154C63
		public void UDPSIGNEXAsync(string sn, string pwd, string subcode, string sign, string comName)
		{
			this.UDPSIGNEXAsync(sn, pwd, subcode, sign, comName, null);
		}

		// Token: 0x060011C2 RID: 4546 RVA: 0x00156A74 File Offset: 0x00154C74
		public void UDPSIGNEXAsync(string sn, string pwd, string subcode, string sign, string comName, object userState)
		{
			if (this.UDPSIGNEXOperationCompleted == null)
			{
				this.UDPSIGNEXOperationCompleted = new SendOrPostCallback(this.OnUDPSIGNEXOperationCompleted);
			}
			base.InvokeAsync("UDPSIGNEX", new object[]
			{
				sn,
				pwd,
				subcode,
				sign,
				comName
			}, this.UDPSIGNEXOperationCompleted, userState);
		}

		// Token: 0x060011C3 RID: 4547 RVA: 0x00156ACC File Offset: 0x00154CCC
		private void OnUDPSIGNEXOperationCompleted(object arg)
		{
			if (this.UDPSIGNEXCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.UDPSIGNEXCompleted(this, new UDPSIGNEXCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x060011C4 RID: 4548 RVA: 0x00156B14 File Offset: 0x00154D14
		[SoapDocumentMethod("http://tempuri.org/RECSMS", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public MOBody[] RECSMS(string sn, string pwd)
		{
			object[] array = base.Invoke("RECSMS", new object[]
			{
				sn,
				pwd
			});
			return (MOBody[])array[0];
		}

		// Token: 0x060011C5 RID: 4549 RVA: 0x00156B45 File Offset: 0x00154D45
		public void RECSMSAsync(string sn, string pwd)
		{
			this.RECSMSAsync(sn, pwd, null);
		}

		// Token: 0x060011C6 RID: 4550 RVA: 0x00156B50 File Offset: 0x00154D50
		public void RECSMSAsync(string sn, string pwd, object userState)
		{
			if (this.RECSMSOperationCompleted == null)
			{
				this.RECSMSOperationCompleted = new SendOrPostCallback(this.OnRECSMSOperationCompleted);
			}
			base.InvokeAsync("RECSMS", new object[]
			{
				sn,
				pwd
			}, this.RECSMSOperationCompleted, userState);
		}

		// Token: 0x060011C7 RID: 4551 RVA: 0x00156B9C File Offset: 0x00154D9C
		private void OnRECSMSOperationCompleted(object arg)
		{
			if (this.RECSMSCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.RECSMSCompleted(this, new RECSMSCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x060011C8 RID: 4552 RVA: 0x00156BE4 File Offset: 0x00154DE4
		[SoapDocumentMethod("http://tempuri.org/RECSMSEx", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public MOBody[] RECSMSEx(string sn, string pwd, string subcode)
		{
			object[] array = base.Invoke("RECSMSEx", new object[]
			{
				sn,
				pwd,
				subcode
			});
			return (MOBody[])array[0];
		}

		// Token: 0x060011C9 RID: 4553 RVA: 0x00156C19 File Offset: 0x00154E19
		public void RECSMSExAsync(string sn, string pwd, string subcode)
		{
			this.RECSMSExAsync(sn, pwd, subcode, null);
		}

		// Token: 0x060011CA RID: 4554 RVA: 0x00156C28 File Offset: 0x00154E28
		public void RECSMSExAsync(string sn, string pwd, string subcode, object userState)
		{
			if (this.RECSMSExOperationCompleted == null)
			{
				this.RECSMSExOperationCompleted = new SendOrPostCallback(this.OnRECSMSExOperationCompleted);
			}
			base.InvokeAsync("RECSMSEx", new object[]
			{
				sn,
				pwd,
				subcode
			}, this.RECSMSExOperationCompleted, userState);
		}

		// Token: 0x060011CB RID: 4555 RVA: 0x00156C78 File Offset: 0x00154E78
		private void OnRECSMSExOperationCompleted(object arg)
		{
			if (this.RECSMSExCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.RECSMSExCompleted(this, new RECSMSExCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x060011CC RID: 4556 RVA: 0x00156CC0 File Offset: 0x00154EC0
		[SoapDocumentMethod("http://tempuri.org/RECSMS_UTF8", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public MOBody[] RECSMS_UTF8(string sn, string pwd)
		{
			object[] array = base.Invoke("RECSMS_UTF8", new object[]
			{
				sn,
				pwd
			});
			return (MOBody[])array[0];
		}

		// Token: 0x060011CD RID: 4557 RVA: 0x00156CF1 File Offset: 0x00154EF1
		public void RECSMS_UTF8Async(string sn, string pwd)
		{
			this.RECSMS_UTF8Async(sn, pwd, null);
		}

		// Token: 0x060011CE RID: 4558 RVA: 0x00156CFC File Offset: 0x00154EFC
		public void RECSMS_UTF8Async(string sn, string pwd, object userState)
		{
			if (this.RECSMS_UTF8OperationCompleted == null)
			{
				this.RECSMS_UTF8OperationCompleted = new SendOrPostCallback(this.OnRECSMS_UTF8OperationCompleted);
			}
			base.InvokeAsync("RECSMS_UTF8", new object[]
			{
				sn,
				pwd
			}, this.RECSMS_UTF8OperationCompleted, userState);
		}

		// Token: 0x060011CF RID: 4559 RVA: 0x00156D48 File Offset: 0x00154F48
		private void OnRECSMS_UTF8OperationCompleted(object arg)
		{
			if (this.RECSMS_UTF8Completed != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.RECSMS_UTF8Completed(this, new RECSMS_UTF8CompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x060011D0 RID: 4560 RVA: 0x00156D90 File Offset: 0x00154F90
		[SoapDocumentMethod("http://tempuri.org/RECSMSEx_UTF8", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public MOBody[] RECSMSEx_UTF8(string sn, string pwd, string subcode)
		{
			object[] array = base.Invoke("RECSMSEx_UTF8", new object[]
			{
				sn,
				pwd,
				subcode
			});
			return (MOBody[])array[0];
		}

		// Token: 0x060011D1 RID: 4561 RVA: 0x00156DC5 File Offset: 0x00154FC5
		public void RECSMSEx_UTF8Async(string sn, string pwd, string subcode)
		{
			this.RECSMSEx_UTF8Async(sn, pwd, subcode, null);
		}

		// Token: 0x060011D2 RID: 4562 RVA: 0x00156DD4 File Offset: 0x00154FD4
		public void RECSMSEx_UTF8Async(string sn, string pwd, string subcode, object userState)
		{
			if (this.RECSMSEx_UTF8OperationCompleted == null)
			{
				this.RECSMSEx_UTF8OperationCompleted = new SendOrPostCallback(this.OnRECSMSEx_UTF8OperationCompleted);
			}
			base.InvokeAsync("RECSMSEx_UTF8", new object[]
			{
				sn,
				pwd,
				subcode
			}, this.RECSMSEx_UTF8OperationCompleted, userState);
		}

		// Token: 0x060011D3 RID: 4563 RVA: 0x00156E24 File Offset: 0x00155024
		private void OnRECSMSEx_UTF8OperationCompleted(object arg)
		{
			if (this.RECSMSEx_UTF8Completed != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.RECSMSEx_UTF8Completed(this, new RECSMSEx_UTF8CompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x060011D4 RID: 4564 RVA: 0x00156E6C File Offset: 0x0015506C
		[SoapDocumentMethod("http://tempuri.org/Register", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string Register(string sn, string pwd, string province, string city, string trade, string entname, string linkman, string phone, string mobile, string email, string fax, string address, string postcode, string sign)
		{
			object[] array = base.Invoke("Register", new object[]
			{
				sn,
				pwd,
				province,
				city,
				trade,
				entname,
				linkman,
				phone,
				mobile,
				email,
				fax,
				address,
				postcode,
				sign
			});
			return (string)array[0];
		}

		// Token: 0x060011D5 RID: 4565 RVA: 0x00156EE0 File Offset: 0x001550E0
		public void RegisterAsync(string sn, string pwd, string province, string city, string trade, string entname, string linkman, string phone, string mobile, string email, string fax, string address, string postcode, string sign)
		{
			this.RegisterAsync(sn, pwd, province, city, trade, entname, linkman, phone, mobile, email, fax, address, postcode, sign, null);
		}

		// Token: 0x060011D6 RID: 4566 RVA: 0x00156F10 File Offset: 0x00155110
		public void RegisterAsync(string sn, string pwd, string province, string city, string trade, string entname, string linkman, string phone, string mobile, string email, string fax, string address, string postcode, string sign, object userState)
		{
			if (this.RegisterOperationCompleted == null)
			{
				this.RegisterOperationCompleted = new SendOrPostCallback(this.OnRegisterOperationCompleted);
			}
			base.InvokeAsync("Register", new object[]
			{
				sn,
				pwd,
				province,
				city,
				trade,
				entname,
				linkman,
				phone,
				mobile,
				email,
				fax,
				address,
				postcode,
				sign
			}, this.RegisterOperationCompleted, userState);
		}

		// Token: 0x060011D7 RID: 4567 RVA: 0x00156F9C File Offset: 0x0015519C
		private void OnRegisterOperationCompleted(object arg)
		{
			if (this.RegisterCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.RegisterCompleted(this, new RegisterCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x060011D8 RID: 4568 RVA: 0x00156FE4 File Offset: 0x001551E4
		[SoapDocumentMethod("http://tempuri.org/GetFlag", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string GetFlag(string sn, string pwd)
		{
			object[] array = base.Invoke("GetFlag", new object[]
			{
				sn,
				pwd
			});
			return (string)array[0];
		}

		// Token: 0x060011D9 RID: 4569 RVA: 0x00157015 File Offset: 0x00155215
		public void GetFlagAsync(string sn, string pwd)
		{
			this.GetFlagAsync(sn, pwd, null);
		}

		// Token: 0x060011DA RID: 4570 RVA: 0x00157020 File Offset: 0x00155220
		public void GetFlagAsync(string sn, string pwd, object userState)
		{
			if (this.GetFlagOperationCompleted == null)
			{
				this.GetFlagOperationCompleted = new SendOrPostCallback(this.OnGetFlagOperationCompleted);
			}
			base.InvokeAsync("GetFlag", new object[]
			{
				sn,
				pwd
			}, this.GetFlagOperationCompleted, userState);
		}

		// Token: 0x060011DB RID: 4571 RVA: 0x0015706C File Offset: 0x0015526C
		private void OnGetFlagOperationCompleted(object arg)
		{
			if (this.GetFlagCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetFlagCompleted(this, new GetFlagCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x060011DC RID: 4572 RVA: 0x001570B4 File Offset: 0x001552B4
		[SoapDocumentMethod("http://tempuri.org/SMSTest", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string SMSTest(string sn, string pwd, string mobile)
		{
			object[] array = base.Invoke("SMSTest", new object[]
			{
				sn,
				pwd,
				mobile
			});
			return (string)array[0];
		}

		// Token: 0x060011DD RID: 4573 RVA: 0x001570E9 File Offset: 0x001552E9
		public void SMSTestAsync(string sn, string pwd, string mobile)
		{
			this.SMSTestAsync(sn, pwd, mobile, null);
		}

		// Token: 0x060011DE RID: 4574 RVA: 0x001570F8 File Offset: 0x001552F8
		public void SMSTestAsync(string sn, string pwd, string mobile, object userState)
		{
			if (this.SMSTestOperationCompleted == null)
			{
				this.SMSTestOperationCompleted = new SendOrPostCallback(this.OnSMSTestOperationCompleted);
			}
			base.InvokeAsync("SMSTest", new object[]
			{
				sn,
				pwd,
				mobile
			}, this.SMSTestOperationCompleted, userState);
		}

		// Token: 0x060011DF RID: 4575 RVA: 0x00157148 File Offset: 0x00155348
		private void OnSMSTestOperationCompleted(object arg)
		{
			if (this.SMSTestCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.SMSTestCompleted(this, new SMSTestCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x060011E0 RID: 4576 RVA: 0x00157190 File Offset: 0x00155390
		[SoapDocumentMethod("http://tempuri.org/TestCode", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string TestCode(string content, string code, string type)
		{
			object[] array = base.Invoke("TestCode", new object[]
			{
				content,
				code,
				type
			});
			return (string)array[0];
		}

		// Token: 0x060011E1 RID: 4577 RVA: 0x001571C5 File Offset: 0x001553C5
		public void TestCodeAsync(string content, string code, string type)
		{
			this.TestCodeAsync(content, code, type, null);
		}

		// Token: 0x060011E2 RID: 4578 RVA: 0x001571D4 File Offset: 0x001553D4
		public void TestCodeAsync(string content, string code, string type, object userState)
		{
			if (this.TestCodeOperationCompleted == null)
			{
				this.TestCodeOperationCompleted = new SendOrPostCallback(this.OnTestCodeOperationCompleted);
			}
			base.InvokeAsync("TestCode", new object[]
			{
				content,
				code,
				type
			}, this.TestCodeOperationCompleted, userState);
		}

		// Token: 0x060011E3 RID: 4579 RVA: 0x00157224 File Offset: 0x00155424
		private void OnTestCodeOperationCompleted(object arg)
		{
			if (this.TestCodeCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.TestCodeCompleted(this, new TestCodeCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x060011E4 RID: 4580 RVA: 0x0015726C File Offset: 0x0015546C
		[SoapDocumentMethod("http://tempuri.org/GetAllInfo", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public RegistryInfo GetAllInfo(string sn, string pwd)
		{
			object[] array = base.Invoke("GetAllInfo", new object[]
			{
				sn,
				pwd
			});
			return (RegistryInfo)array[0];
		}

		// Token: 0x060011E5 RID: 4581 RVA: 0x0015729D File Offset: 0x0015549D
		public void GetAllInfoAsync(string sn, string pwd)
		{
			this.GetAllInfoAsync(sn, pwd, null);
		}

		// Token: 0x060011E6 RID: 4582 RVA: 0x001572A8 File Offset: 0x001554A8
		public void GetAllInfoAsync(string sn, string pwd, object userState)
		{
			if (this.GetAllInfoOperationCompleted == null)
			{
				this.GetAllInfoOperationCompleted = new SendOrPostCallback(this.OnGetAllInfoOperationCompleted);
			}
			base.InvokeAsync("GetAllInfo", new object[]
			{
				sn,
				pwd
			}, this.GetAllInfoOperationCompleted, userState);
		}

		// Token: 0x060011E7 RID: 4583 RVA: 0x001572F4 File Offset: 0x001554F4
		private void OnGetAllInfoOperationCompleted(object arg)
		{
			if (this.GetAllInfoCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetAllInfoCompleted(this, new GetAllInfoCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x060011E8 RID: 4584 RVA: 0x0015733C File Offset: 0x0015553C
		[SoapDocumentMethod("http://tempuri.org/GetAllInfo2", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public RegistryInfo2 GetAllInfo2(string sn, string pwd, string ver, string oem)
		{
			object[] array = base.Invoke("GetAllInfo2", new object[]
			{
				sn,
				pwd,
				ver,
				oem
			});
			return (RegistryInfo2)array[0];
		}

		// Token: 0x060011E9 RID: 4585 RVA: 0x00157376 File Offset: 0x00155576
		public void GetAllInfo2Async(string sn, string pwd, string ver, string oem)
		{
			this.GetAllInfo2Async(sn, pwd, ver, oem, null);
		}

		// Token: 0x060011EA RID: 4586 RVA: 0x00157384 File Offset: 0x00155584
		public void GetAllInfo2Async(string sn, string pwd, string ver, string oem, object userState)
		{
			if (this.GetAllInfo2OperationCompleted == null)
			{
				this.GetAllInfo2OperationCompleted = new SendOrPostCallback(this.OnGetAllInfo2OperationCompleted);
			}
			base.InvokeAsync("GetAllInfo2", new object[]
			{
				sn,
				pwd,
				ver,
				oem
			}, this.GetAllInfo2OperationCompleted, userState);
		}

		// Token: 0x060011EB RID: 4587 RVA: 0x001573D8 File Offset: 0x001555D8
		private void OnGetAllInfo2OperationCompleted(object arg)
		{
			if (this.GetAllInfo2Completed != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetAllInfo2Completed(this, new GetAllInfo2CompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x060011EC RID: 4588 RVA: 0x00157420 File Offset: 0x00155620
		[SoapDocumentMethod("http://tempuri.org/SetGaoDuan", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public double SetGaoDuan(string sn, string pwd, string gd)
		{
			object[] array = base.Invoke("SetGaoDuan", new object[]
			{
				sn,
				pwd,
				gd
			});
			return (double)array[0];
		}

		// Token: 0x060011ED RID: 4589 RVA: 0x00157455 File Offset: 0x00155655
		public void SetGaoDuanAsync(string sn, string pwd, string gd)
		{
			this.SetGaoDuanAsync(sn, pwd, gd, null);
		}

		// Token: 0x060011EE RID: 4590 RVA: 0x00157464 File Offset: 0x00155664
		public void SetGaoDuanAsync(string sn, string pwd, string gd, object userState)
		{
			if (this.SetGaoDuanOperationCompleted == null)
			{
				this.SetGaoDuanOperationCompleted = new SendOrPostCallback(this.OnSetGaoDuanOperationCompleted);
			}
			base.InvokeAsync("SetGaoDuan", new object[]
			{
				sn,
				pwd,
				gd
			}, this.SetGaoDuanOperationCompleted, userState);
		}

		// Token: 0x060011EF RID: 4591 RVA: 0x001574B4 File Offset: 0x001556B4
		private void OnSetGaoDuanOperationCompleted(object arg)
		{
			if (this.SetGaoDuanCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.SetGaoDuanCompleted(this, new SetGaoDuanCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x060011F0 RID: 4592 RVA: 0x001574FC File Offset: 0x001556FC
		[SoapDocumentMethod("http://tempuri.org/GetGaoDuan", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string GetGaoDuan(string sn, string pwd)
		{
			object[] array = base.Invoke("GetGaoDuan", new object[]
			{
				sn,
				pwd
			});
			return (string)array[0];
		}

		// Token: 0x060011F1 RID: 4593 RVA: 0x0015752D File Offset: 0x0015572D
		public void GetGaoDuanAsync(string sn, string pwd)
		{
			this.GetGaoDuanAsync(sn, pwd, null);
		}

		// Token: 0x060011F2 RID: 4594 RVA: 0x00157538 File Offset: 0x00155738
		public void GetGaoDuanAsync(string sn, string pwd, object userState)
		{
			if (this.GetGaoDuanOperationCompleted == null)
			{
				this.GetGaoDuanOperationCompleted = new SendOrPostCallback(this.OnGetGaoDuanOperationCompleted);
			}
			base.InvokeAsync("GetGaoDuan", new object[]
			{
				sn,
				pwd
			}, this.GetGaoDuanOperationCompleted, userState);
		}

		// Token: 0x060011F3 RID: 4595 RVA: 0x00157584 File Offset: 0x00155784
		private void OnGetGaoDuanOperationCompleted(object arg)
		{
			if (this.GetGaoDuanCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetGaoDuanCompleted(this, new GetGaoDuanCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x060011F4 RID: 4596 RVA: 0x001575CC File Offset: 0x001557CC
		[SoapDocumentMethod("http://tempuri.org/mt", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string mt(string sn, string pwd, string mobile, string content, string ext, string stime, string rrid)
		{
			object[] array = base.Invoke("mt", new object[]
			{
				sn,
				pwd,
				mobile,
				content,
				ext,
				stime,
				rrid
			});
			return (string)array[0];
		}

		// Token: 0x060011F5 RID: 4597 RVA: 0x00157618 File Offset: 0x00155818
		public void mtAsync(string sn, string pwd, string mobile, string content, string ext, string stime, string rrid)
		{
			this.mtAsync(sn, pwd, mobile, content, ext, stime, rrid, null);
		}

		// Token: 0x060011F6 RID: 4598 RVA: 0x00157638 File Offset: 0x00155838
		public void mtAsync(string sn, string pwd, string mobile, string content, string ext, string stime, string rrid, object userState)
		{
			if (this.mtOperationCompleted == null)
			{
				this.mtOperationCompleted = new SendOrPostCallback(this.OnmtOperationCompleted);
			}
			base.InvokeAsync("mt", new object[]
			{
				sn,
				pwd,
				mobile,
				content,
				ext,
				stime,
				rrid
			}, this.mtOperationCompleted, userState);
		}

		// Token: 0x060011F7 RID: 4599 RVA: 0x0015769C File Offset: 0x0015589C
		private void OnmtOperationCompleted(object arg)
		{
			if (this.mtCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.mtCompleted(this, new mtCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x060011F8 RID: 4600 RVA: 0x001576E4 File Offset: 0x001558E4
		[SoapDocumentMethod("http://tempuri.org/mdSmsSend", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string mdSmsSend(string sn, string pwd, string mobile, string content, string ext, string stime, string rrid)
		{
			object[] array = base.Invoke("mdSmsSend", new object[]
			{
				sn,
				pwd,
				mobile,
				content,
				ext,
				stime,
				rrid
			});
			return (string)array[0];
		}

		// Token: 0x060011F9 RID: 4601 RVA: 0x00157730 File Offset: 0x00155930
		public void mdSmsSendAsync(string sn, string pwd, string mobile, string content, string ext, string stime, string rrid)
		{
			this.mdSmsSendAsync(sn, pwd, mobile, content, ext, stime, rrid, null);
		}

		// Token: 0x060011FA RID: 4602 RVA: 0x00157750 File Offset: 0x00155950
		public void mdSmsSendAsync(string sn, string pwd, string mobile, string content, string ext, string stime, string rrid, object userState)
		{
			if (this.mdSmsSendOperationCompleted == null)
			{
				this.mdSmsSendOperationCompleted = new SendOrPostCallback(this.OnmdSmsSendOperationCompleted);
			}
			base.InvokeAsync("mdSmsSend", new object[]
			{
				sn,
				pwd,
				mobile,
				content,
				ext,
				stime,
				rrid
			}, this.mdSmsSendOperationCompleted, userState);
		}

		// Token: 0x060011FB RID: 4603 RVA: 0x001577B4 File Offset: 0x001559B4
		private void OnmdSmsSendOperationCompleted(object arg)
		{
			if (this.mdSmsSendCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.mdSmsSendCompleted(this, new mdSmsSendCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x060011FC RID: 4604 RVA: 0x001577FC File Offset: 0x001559FC
		[SoapDocumentMethod("http://tempuri.org/mdSmsSend_u", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string mdSmsSend_u(string sn, string pwd, string mobile, string content, string ext, string stime, string rrid)
		{
			object[] array = base.Invoke("mdSmsSend_u", new object[]
			{
				sn,
				pwd,
				mobile,
				content,
				ext,
				stime,
				rrid
			});
			return (string)array[0];
		}

		// Token: 0x060011FD RID: 4605 RVA: 0x00157848 File Offset: 0x00155A48
		public void mdSmsSend_uAsync(string sn, string pwd, string mobile, string content, string ext, string stime, string rrid)
		{
			this.mdSmsSend_uAsync(sn, pwd, mobile, content, ext, stime, rrid, null);
		}

		// Token: 0x060011FE RID: 4606 RVA: 0x00157868 File Offset: 0x00155A68
		public void mdSmsSend_uAsync(string sn, string pwd, string mobile, string content, string ext, string stime, string rrid, object userState)
		{
			if (this.mdSmsSend_uOperationCompleted == null)
			{
				this.mdSmsSend_uOperationCompleted = new SendOrPostCallback(this.OnmdSmsSend_uOperationCompleted);
			}
			base.InvokeAsync("mdSmsSend_u", new object[]
			{
				sn,
				pwd,
				mobile,
				content,
				ext,
				stime,
				rrid
			}, this.mdSmsSend_uOperationCompleted, userState);
		}

		// Token: 0x060011FF RID: 4607 RVA: 0x001578CC File Offset: 0x00155ACC
		private void OnmdSmsSend_uOperationCompleted(object arg)
		{
			if (this.mdSmsSend_uCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.mdSmsSend_uCompleted(this, new mdSmsSend_uCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06001200 RID: 4608 RVA: 0x00157914 File Offset: 0x00155B14
		[SoapDocumentMethod("http://tempuri.org/mdSmsSend_DES", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string mdSmsSend_DES(string sn, string pwd, string mobile, string content, string ext, string stime, string rrid)
		{
			object[] array = base.Invoke("mdSmsSend_DES", new object[]
			{
				sn,
				pwd,
				mobile,
				content,
				ext,
				stime,
				rrid
			});
			return (string)array[0];
		}

		// Token: 0x06001201 RID: 4609 RVA: 0x00157960 File Offset: 0x00155B60
		public void mdSmsSend_DESAsync(string sn, string pwd, string mobile, string content, string ext, string stime, string rrid)
		{
			this.mdSmsSend_DESAsync(sn, pwd, mobile, content, ext, stime, rrid, null);
		}

		// Token: 0x06001202 RID: 4610 RVA: 0x00157980 File Offset: 0x00155B80
		public void mdSmsSend_DESAsync(string sn, string pwd, string mobile, string content, string ext, string stime, string rrid, object userState)
		{
			if (this.mdSmsSend_DESOperationCompleted == null)
			{
				this.mdSmsSend_DESOperationCompleted = new SendOrPostCallback(this.OnmdSmsSend_DESOperationCompleted);
			}
			base.InvokeAsync("mdSmsSend_DES", new object[]
			{
				sn,
				pwd,
				mobile,
				content,
				ext,
				stime,
				rrid
			}, this.mdSmsSend_DESOperationCompleted, userState);
		}

		// Token: 0x06001203 RID: 4611 RVA: 0x001579E4 File Offset: 0x00155BE4
		private void OnmdSmsSend_DESOperationCompleted(object arg)
		{
			if (this.mdSmsSend_DESCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.mdSmsSend_DESCompleted(this, new mdSmsSend_DESCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06001204 RID: 4612 RVA: 0x00157A2C File Offset: 0x00155C2C
		[SoapDocumentMethod("http://tempuri.org/mdSmsSend_AES", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string mdSmsSend_AES(string sn, string pwd, string mobile, string content, string ext, string stime, string rrid)
		{
			object[] array = base.Invoke("mdSmsSend_AES", new object[]
			{
				sn,
				pwd,
				mobile,
				content,
				ext,
				stime,
				rrid
			});
			return (string)array[0];
		}

		// Token: 0x06001205 RID: 4613 RVA: 0x00157A78 File Offset: 0x00155C78
		public void mdSmsSend_AESAsync(string sn, string pwd, string mobile, string content, string ext, string stime, string rrid)
		{
			this.mdSmsSend_AESAsync(sn, pwd, mobile, content, ext, stime, rrid, null);
		}

		// Token: 0x06001206 RID: 4614 RVA: 0x00157A98 File Offset: 0x00155C98
		public void mdSmsSend_AESAsync(string sn, string pwd, string mobile, string content, string ext, string stime, string rrid, object userState)
		{
			if (this.mdSmsSend_AESOperationCompleted == null)
			{
				this.mdSmsSend_AESOperationCompleted = new SendOrPostCallback(this.OnmdSmsSend_AESOperationCompleted);
			}
			base.InvokeAsync("mdSmsSend_AES", new object[]
			{
				sn,
				pwd,
				mobile,
				content,
				ext,
				stime,
				rrid
			}, this.mdSmsSend_AESOperationCompleted, userState);
		}

		// Token: 0x06001207 RID: 4615 RVA: 0x00157AFC File Offset: 0x00155CFC
		private void OnmdSmsSend_AESOperationCompleted(object arg)
		{
			if (this.mdSmsSend_AESCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.mdSmsSend_AESCompleted(this, new mdSmsSend_AESCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06001208 RID: 4616 RVA: 0x00157B44 File Offset: 0x00155D44
		[SoapDocumentMethod("http://tempuri.org/mdSmsSend_g", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string mdSmsSend_g(string sn, string pwd, string mobile, string content, string ext, string stime, string rrid)
		{
			object[] array = base.Invoke("mdSmsSend_g", new object[]
			{
				sn,
				pwd,
				mobile,
				content,
				ext,
				stime,
				rrid
			});
			return (string)array[0];
		}

		// Token: 0x06001209 RID: 4617 RVA: 0x00157B90 File Offset: 0x00155D90
		public void mdSmsSend_gAsync(string sn, string pwd, string mobile, string content, string ext, string stime, string rrid)
		{
			this.mdSmsSend_gAsync(sn, pwd, mobile, content, ext, stime, rrid, null);
		}

		// Token: 0x0600120A RID: 4618 RVA: 0x00157BB0 File Offset: 0x00155DB0
		public void mdSmsSend_gAsync(string sn, string pwd, string mobile, string content, string ext, string stime, string rrid, object userState)
		{
			if (this.mdSmsSend_gOperationCompleted == null)
			{
				this.mdSmsSend_gOperationCompleted = new SendOrPostCallback(this.OnmdSmsSend_gOperationCompleted);
			}
			base.InvokeAsync("mdSmsSend_g", new object[]
			{
				sn,
				pwd,
				mobile,
				content,
				ext,
				stime,
				rrid
			}, this.mdSmsSend_gOperationCompleted, userState);
		}

		// Token: 0x0600120B RID: 4619 RVA: 0x00157C14 File Offset: 0x00155E14
		private void OnmdSmsSend_gOperationCompleted(object arg)
		{
			if (this.mdSmsSend_gCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.mdSmsSend_gCompleted(this, new mdSmsSend_gCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x0600120C RID: 4620 RVA: 0x00157C5C File Offset: 0x00155E5C
		[SoapDocumentMethod("http://tempuri.org/mo", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string mo(string sn, string pwd)
		{
			object[] array = base.Invoke("mo", new object[]
			{
				sn,
				pwd
			});
			return (string)array[0];
		}

		// Token: 0x0600120D RID: 4621 RVA: 0x00157C8D File Offset: 0x00155E8D
		public void moAsync(string sn, string pwd)
		{
			this.moAsync(sn, pwd, null);
		}

		// Token: 0x0600120E RID: 4622 RVA: 0x00157C98 File Offset: 0x00155E98
		public void moAsync(string sn, string pwd, object userState)
		{
			if (this.moOperationCompleted == null)
			{
				this.moOperationCompleted = new SendOrPostCallback(this.OnmoOperationCompleted);
			}
			base.InvokeAsync("mo", new object[]
			{
				sn,
				pwd
			}, this.moOperationCompleted, userState);
		}

		// Token: 0x0600120F RID: 4623 RVA: 0x00157CE4 File Offset: 0x00155EE4
		private void OnmoOperationCompleted(object arg)
		{
			if (this.moCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.moCompleted(this, new moCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06001210 RID: 4624 RVA: 0x00157D2C File Offset: 0x00155F2C
		[SoapDocumentMethod("http://tempuri.org/mo2", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string mo2(string sn, string pwd, int maxID)
		{
			object[] array = base.Invoke("mo2", new object[]
			{
				sn,
				pwd,
				maxID
			});
			return (string)array[0];
		}

		// Token: 0x06001211 RID: 4625 RVA: 0x00157D66 File Offset: 0x00155F66
		public void mo2Async(string sn, string pwd, int maxID)
		{
			this.mo2Async(sn, pwd, maxID, null);
		}

		// Token: 0x06001212 RID: 4626 RVA: 0x00157D74 File Offset: 0x00155F74
		public void mo2Async(string sn, string pwd, int maxID, object userState)
		{
			if (this.mo2OperationCompleted == null)
			{
				this.mo2OperationCompleted = new SendOrPostCallback(this.Onmo2OperationCompleted);
			}
			base.InvokeAsync("mo2", new object[]
			{
				sn,
				pwd,
				maxID
			}, this.mo2OperationCompleted, userState);
		}

		// Token: 0x06001213 RID: 4627 RVA: 0x00157DC8 File Offset: 0x00155FC8
		private void Onmo2OperationCompleted(object arg)
		{
			if (this.mo2Completed != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.mo2Completed(this, new mo2CompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06001214 RID: 4628 RVA: 0x00157E10 File Offset: 0x00156010
		[SoapDocumentMethod("http://tempuri.org/report", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string report(string sn, string pwd, long maxid)
		{
			object[] array = base.Invoke("report", new object[]
			{
				sn,
				pwd,
				maxid
			});
			return (string)array[0];
		}

		// Token: 0x06001215 RID: 4629 RVA: 0x00157E4A File Offset: 0x0015604A
		public void reportAsync(string sn, string pwd, long maxid)
		{
			this.reportAsync(sn, pwd, maxid, null);
		}

		// Token: 0x06001216 RID: 4630 RVA: 0x00157E58 File Offset: 0x00156058
		public void reportAsync(string sn, string pwd, long maxid, object userState)
		{
			if (this.reportOperationCompleted == null)
			{
				this.reportOperationCompleted = new SendOrPostCallback(this.OnreportOperationCompleted);
			}
			base.InvokeAsync("report", new object[]
			{
				sn,
				pwd,
				maxid
			}, this.reportOperationCompleted, userState);
		}

		// Token: 0x06001217 RID: 4631 RVA: 0x00157EAC File Offset: 0x001560AC
		private void OnreportOperationCompleted(object arg)
		{
			if (this.reportCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.reportCompleted(this, new reportCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06001218 RID: 4632 RVA: 0x00157EF4 File Offset: 0x001560F4
		[SoapDocumentMethod("http://tempuri.org/report2", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string report2(string sn, string pwd, long maxid, string rrid)
		{
			object[] array = base.Invoke("report2", new object[]
			{
				sn,
				pwd,
				maxid,
				rrid
			});
			return (string)array[0];
		}

		// Token: 0x06001219 RID: 4633 RVA: 0x00157F33 File Offset: 0x00156133
		public void report2Async(string sn, string pwd, long maxid, string rrid)
		{
			this.report2Async(sn, pwd, maxid, rrid, null);
		}

		// Token: 0x0600121A RID: 4634 RVA: 0x00157F44 File Offset: 0x00156144
		public void report2Async(string sn, string pwd, long maxid, string rrid, object userState)
		{
			if (this.report2OperationCompleted == null)
			{
				this.report2OperationCompleted = new SendOrPostCallback(this.Onreport2OperationCompleted);
			}
			base.InvokeAsync("report2", new object[]
			{
				sn,
				pwd,
				maxid,
				rrid
			}, this.report2OperationCompleted, userState);
		}

		// Token: 0x0600121B RID: 4635 RVA: 0x00157F9C File Offset: 0x0015619C
		private void Onreport2OperationCompleted(object arg)
		{
			if (this.report2Completed != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.report2Completed(this, new report2CompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x0600121C RID: 4636 RVA: 0x00157FE4 File Offset: 0x001561E4
		[SoapDocumentMethod("http://tempuri.org/report2DES", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string report2DES(string sn, string pwd, long maxid, string rrid)
		{
			object[] array = base.Invoke("report2DES", new object[]
			{
				sn,
				pwd,
				maxid,
				rrid
			});
			return (string)array[0];
		}

		// Token: 0x0600121D RID: 4637 RVA: 0x00158023 File Offset: 0x00156223
		public void report2DESAsync(string sn, string pwd, long maxid, string rrid)
		{
			this.report2DESAsync(sn, pwd, maxid, rrid, null);
		}

		// Token: 0x0600121E RID: 4638 RVA: 0x00158034 File Offset: 0x00156234
		public void report2DESAsync(string sn, string pwd, long maxid, string rrid, object userState)
		{
			if (this.report2DESOperationCompleted == null)
			{
				this.report2DESOperationCompleted = new SendOrPostCallback(this.Onreport2DESOperationCompleted);
			}
			base.InvokeAsync("report2DES", new object[]
			{
				sn,
				pwd,
				maxid,
				rrid
			}, this.report2DESOperationCompleted, userState);
		}

		// Token: 0x0600121F RID: 4639 RVA: 0x0015808C File Offset: 0x0015628C
		private void Onreport2DESOperationCompleted(object arg)
		{
			if (this.report2DESCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.report2DESCompleted(this, new report2DESCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06001220 RID: 4640 RVA: 0x001580D4 File Offset: 0x001562D4
		[SoapDocumentMethod("http://tempuri.org/msgid", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string msgid(string sn, string pwd)
		{
			object[] array = base.Invoke("msgid", new object[]
			{
				sn,
				pwd
			});
			return (string)array[0];
		}

		// Token: 0x06001221 RID: 4641 RVA: 0x00158105 File Offset: 0x00156305
		public void msgidAsync(string sn, string pwd)
		{
			this.msgidAsync(sn, pwd, null);
		}

		// Token: 0x06001222 RID: 4642 RVA: 0x00158110 File Offset: 0x00156310
		public void msgidAsync(string sn, string pwd, object userState)
		{
			if (this.msgidOperationCompleted == null)
			{
				this.msgidOperationCompleted = new SendOrPostCallback(this.OnmsgidOperationCompleted);
			}
			base.InvokeAsync("msgid", new object[]
			{
				sn,
				pwd
			}, this.msgidOperationCompleted, userState);
		}

		// Token: 0x06001223 RID: 4643 RVA: 0x0015815C File Offset: 0x0015635C
		private void OnmsgidOperationCompleted(object arg)
		{
			if (this.msgidCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.msgidCompleted(this, new msgidCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06001224 RID: 4644 RVA: 0x001581A4 File Offset: 0x001563A4
		[SoapDocumentMethod("http://tempuri.org/balance", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string balance(string sn, string pwd)
		{
			object[] array = base.Invoke("balance", new object[]
			{
				sn,
				pwd
			});
			return (string)array[0];
		}

		// Token: 0x06001225 RID: 4645 RVA: 0x001581D5 File Offset: 0x001563D5
		public void balanceAsync(string sn, string pwd)
		{
			this.balanceAsync(sn, pwd, null);
		}

		// Token: 0x06001226 RID: 4646 RVA: 0x001581E0 File Offset: 0x001563E0
		public void balanceAsync(string sn, string pwd, object userState)
		{
			if (this.balanceOperationCompleted == null)
			{
				this.balanceOperationCompleted = new SendOrPostCallback(this.OnbalanceOperationCompleted);
			}
			base.InvokeAsync("balance", new object[]
			{
				sn,
				pwd
			}, this.balanceOperationCompleted, userState);
		}

		// Token: 0x06001227 RID: 4647 RVA: 0x0015822C File Offset: 0x0015642C
		private void OnbalanceOperationCompleted(object arg)
		{
			if (this.balanceCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.balanceCompleted(this, new balanceCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06001228 RID: 4648 RVA: 0x00158274 File Offset: 0x00156474
		[SoapDocumentMethod("http://tempuri.org/gxmt", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string gxmt(string sn, string pwd, string mobile, string content, string ext, string stime, string rrid)
		{
			object[] array = base.Invoke("gxmt", new object[]
			{
				sn,
				pwd,
				mobile,
				content,
				ext,
				stime,
				rrid
			});
			return (string)array[0];
		}

		// Token: 0x06001229 RID: 4649 RVA: 0x001582C0 File Offset: 0x001564C0
		public void gxmtAsync(string sn, string pwd, string mobile, string content, string ext, string stime, string rrid)
		{
			this.gxmtAsync(sn, pwd, mobile, content, ext, stime, rrid, null);
		}

		// Token: 0x0600122A RID: 4650 RVA: 0x001582E0 File Offset: 0x001564E0
		public void gxmtAsync(string sn, string pwd, string mobile, string content, string ext, string stime, string rrid, object userState)
		{
			if (this.gxmtOperationCompleted == null)
			{
				this.gxmtOperationCompleted = new SendOrPostCallback(this.OngxmtOperationCompleted);
			}
			base.InvokeAsync("gxmt", new object[]
			{
				sn,
				pwd,
				mobile,
				content,
				ext,
				stime,
				rrid
			}, this.gxmtOperationCompleted, userState);
		}

		// Token: 0x0600122B RID: 4651 RVA: 0x00158344 File Offset: 0x00156544
		private void OngxmtOperationCompleted(object arg)
		{
			if (this.gxmtCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.gxmtCompleted(this, new gxmtCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x0600122C RID: 4652 RVA: 0x0015838C File Offset: 0x0015658C
		[SoapDocumentMethod("http://tempuri.org/fileMT", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string fileMT(string sn, string pwd, string fname, string rrid, int sort, int total, int ftype, string content)
		{
			object[] array = base.Invoke("fileMT", new object[]
			{
				sn,
				pwd,
				fname,
				rrid,
				sort,
				total,
				ftype,
				content
			});
			return (string)array[0];
		}

		// Token: 0x0600122D RID: 4653 RVA: 0x001583EC File Offset: 0x001565EC
		public void fileMTAsync(string sn, string pwd, string fname, string rrid, int sort, int total, int ftype, string content)
		{
			this.fileMTAsync(sn, pwd, fname, rrid, sort, total, ftype, content, null);
		}

		// Token: 0x0600122E RID: 4654 RVA: 0x00158410 File Offset: 0x00156610
		public void fileMTAsync(string sn, string pwd, string fname, string rrid, int sort, int total, int ftype, string content, object userState)
		{
			if (this.fileMTOperationCompleted == null)
			{
				this.fileMTOperationCompleted = new SendOrPostCallback(this.OnfileMTOperationCompleted);
			}
			base.InvokeAsync("fileMT", new object[]
			{
				sn,
				pwd,
				fname,
				rrid,
				sort,
				total,
				ftype,
				content
			}, this.fileMTOperationCompleted, userState);
		}

		// Token: 0x0600122F RID: 4655 RVA: 0x00158488 File Offset: 0x00156688
		private void OnfileMTOperationCompleted(object arg)
		{
			if (this.fileMTCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.fileMTCompleted(this, new fileMTCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06001230 RID: 4656 RVA: 0x001584D0 File Offset: 0x001566D0
		[SoapDocumentMethod("http://tempuri.org/mmsFileMT", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string mmsFileMT(string sn, string pwd, string rrid, string content)
		{
			object[] array = base.Invoke("mmsFileMT", new object[]
			{
				sn,
				pwd,
				rrid,
				content
			});
			return (string)array[0];
		}

		// Token: 0x06001231 RID: 4657 RVA: 0x0015850A File Offset: 0x0015670A
		public void mmsFileMTAsync(string sn, string pwd, string rrid, string content)
		{
			this.mmsFileMTAsync(sn, pwd, rrid, content, null);
		}

		// Token: 0x06001232 RID: 4658 RVA: 0x00158518 File Offset: 0x00156718
		public void mmsFileMTAsync(string sn, string pwd, string rrid, string content, object userState)
		{
			if (this.mmsFileMTOperationCompleted == null)
			{
				this.mmsFileMTOperationCompleted = new SendOrPostCallback(this.OnmmsFileMTOperationCompleted);
			}
			base.InvokeAsync("mmsFileMT", new object[]
			{
				sn,
				pwd,
				rrid,
				content
			}, this.mmsFileMTOperationCompleted, userState);
		}

		// Token: 0x06001233 RID: 4659 RVA: 0x0015856C File Offset: 0x0015676C
		private void OnmmsFileMTOperationCompleted(object arg)
		{
			if (this.mmsFileMTCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.mmsFileMTCompleted(this, new mmsFileMTCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06001234 RID: 4660 RVA: 0x001585B4 File Offset: 0x001567B4
		[SoapDocumentMethod("http://tempuri.org/mdMmsSend", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string mdMmsSend(string sn, string pwd, string title, string mobile, string content, string stime)
		{
			object[] array = base.Invoke("mdMmsSend", new object[]
			{
				sn,
				pwd,
				title,
				mobile,
				content,
				stime
			});
			return (string)array[0];
		}

		// Token: 0x06001235 RID: 4661 RVA: 0x001585F8 File Offset: 0x001567F8
		public void mdMmsSendAsync(string sn, string pwd, string title, string mobile, string content, string stime)
		{
			this.mdMmsSendAsync(sn, pwd, title, mobile, content, stime, null);
		}

		// Token: 0x06001236 RID: 4662 RVA: 0x0015860C File Offset: 0x0015680C
		public void mdMmsSendAsync(string sn, string pwd, string title, string mobile, string content, string stime, object userState)
		{
			if (this.mdMmsSendOperationCompleted == null)
			{
				this.mdMmsSendOperationCompleted = new SendOrPostCallback(this.OnmdMmsSendOperationCompleted);
			}
			base.InvokeAsync("mdMmsSend", new object[]
			{
				sn,
				pwd,
				title,
				mobile,
				content,
				stime
			}, this.mdMmsSendOperationCompleted, userState);
		}

		// Token: 0x06001237 RID: 4663 RVA: 0x0015866C File Offset: 0x0015686C
		private void OnmdMmsSendOperationCompleted(object arg)
		{
			if (this.mdMmsSendCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.mdMmsSendCompleted(this, new mdMmsSendCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06001238 RID: 4664 RVA: 0x001586B4 File Offset: 0x001568B4
		[SoapDocumentMethod("http://tempuri.org/mdMmsSend_ex", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string mdMmsSend_ex(string sn, string pwd, string title, string mobile, string content, string stime, string ext)
		{
			object[] array = base.Invoke("mdMmsSend_ex", new object[]
			{
				sn,
				pwd,
				title,
				mobile,
				content,
				stime,
				ext
			});
			return (string)array[0];
		}

		// Token: 0x06001239 RID: 4665 RVA: 0x00158700 File Offset: 0x00156900
		public void mdMmsSend_exAsync(string sn, string pwd, string title, string mobile, string content, string stime, string ext)
		{
			this.mdMmsSend_exAsync(sn, pwd, title, mobile, content, stime, ext, null);
		}

		// Token: 0x0600123A RID: 4666 RVA: 0x00158720 File Offset: 0x00156920
		public void mdMmsSend_exAsync(string sn, string pwd, string title, string mobile, string content, string stime, string ext, object userState)
		{
			if (this.mdMmsSend_exOperationCompleted == null)
			{
				this.mdMmsSend_exOperationCompleted = new SendOrPostCallback(this.OnmdMmsSend_exOperationCompleted);
			}
			base.InvokeAsync("mdMmsSend_ex", new object[]
			{
				sn,
				pwd,
				title,
				mobile,
				content,
				stime,
				ext
			}, this.mdMmsSend_exOperationCompleted, userState);
		}

		// Token: 0x0600123B RID: 4667 RVA: 0x00158784 File Offset: 0x00156984
		private void OnmdMmsSend_exOperationCompleted(object arg)
		{
			if (this.mdMmsSend_exCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.mdMmsSend_exCompleted(this, new mdMmsSend_exCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x0600123C RID: 4668 RVA: 0x001587CC File Offset: 0x001569CC
		[SoapDocumentMethod("http://tempuri.org/mdMmsSend_uex", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string mdMmsSend_uex(string sn, string pwd, string title, string mobile, string content, string stime, string ext)
		{
			object[] array = base.Invoke("mdMmsSend_uex", new object[]
			{
				sn,
				pwd,
				title,
				mobile,
				content,
				stime,
				ext
			});
			return (string)array[0];
		}

		// Token: 0x0600123D RID: 4669 RVA: 0x00158818 File Offset: 0x00156A18
		public void mdMmsSend_uexAsync(string sn, string pwd, string title, string mobile, string content, string stime, string ext)
		{
			this.mdMmsSend_uexAsync(sn, pwd, title, mobile, content, stime, ext, null);
		}

		// Token: 0x0600123E RID: 4670 RVA: 0x00158838 File Offset: 0x00156A38
		public void mdMmsSend_uexAsync(string sn, string pwd, string title, string mobile, string content, string stime, string ext, object userState)
		{
			if (this.mdMmsSend_uexOperationCompleted == null)
			{
				this.mdMmsSend_uexOperationCompleted = new SendOrPostCallback(this.OnmdMmsSend_uexOperationCompleted);
			}
			base.InvokeAsync("mdMmsSend_uex", new object[]
			{
				sn,
				pwd,
				title,
				mobile,
				content,
				stime,
				ext
			}, this.mdMmsSend_uexOperationCompleted, userState);
		}

		// Token: 0x0600123F RID: 4671 RVA: 0x0015889C File Offset: 0x00156A9C
		private void OnmdMmsSend_uexOperationCompleted(object arg)
		{
			if (this.mdMmsSend_uexCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.mdMmsSend_uexCompleted(this, new mdMmsSend_uexCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06001240 RID: 4672 RVA: 0x001588E4 File Offset: 0x00156AE4
		[SoapDocumentMethod("http://tempuri.org/mdMmsSendF", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string mdMmsSendF(string sn, string pwd, string mobile, string content, string stime)
		{
			object[] array = base.Invoke("mdMmsSendF", new object[]
			{
				sn,
				pwd,
				mobile,
				content,
				stime
			});
			return (string)array[0];
		}

		// Token: 0x06001241 RID: 4673 RVA: 0x00158923 File Offset: 0x00156B23
		public void mdMmsSendFAsync(string sn, string pwd, string mobile, string content, string stime)
		{
			this.mdMmsSendFAsync(sn, pwd, mobile, content, stime, null);
		}

		// Token: 0x06001242 RID: 4674 RVA: 0x00158934 File Offset: 0x00156B34
		public void mdMmsSendFAsync(string sn, string pwd, string mobile, string content, string stime, object userState)
		{
			if (this.mdMmsSendFOperationCompleted == null)
			{
				this.mdMmsSendFOperationCompleted = new SendOrPostCallback(this.OnmdMmsSendFOperationCompleted);
			}
			base.InvokeAsync("mdMmsSendF", new object[]
			{
				sn,
				pwd,
				mobile,
				content,
				stime
			}, this.mdMmsSendFOperationCompleted, userState);
		}

		// Token: 0x06001243 RID: 4675 RVA: 0x0015898C File Offset: 0x00156B8C
		private void OnmdMmsSendFOperationCompleted(object arg)
		{
			if (this.mdMmsSendFCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.mdMmsSendFCompleted(this, new mdMmsSendFCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06001244 RID: 4676 RVA: 0x001589D4 File Offset: 0x00156BD4
		[SoapDocumentMethod("http://tempuri.org/mdAudioSend", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string mdAudioSend(string sn, string pwd, string title, string mobile, string txt, string content, string srcnumber, string stime)
		{
			object[] array = base.Invoke("mdAudioSend", new object[]
			{
				sn,
				pwd,
				title,
				mobile,
				txt,
				content,
				srcnumber,
				stime
			});
			return (string)array[0];
		}

		// Token: 0x06001245 RID: 4677 RVA: 0x00158A24 File Offset: 0x00156C24
		public void mdAudioSendAsync(string sn, string pwd, string title, string mobile, string txt, string content, string srcnumber, string stime)
		{
			this.mdAudioSendAsync(sn, pwd, title, mobile, txt, content, srcnumber, stime, null);
		}

		// Token: 0x06001246 RID: 4678 RVA: 0x00158A48 File Offset: 0x00156C48
		public void mdAudioSendAsync(string sn, string pwd, string title, string mobile, string txt, string content, string srcnumber, string stime, object userState)
		{
			if (this.mdAudioSendOperationCompleted == null)
			{
				this.mdAudioSendOperationCompleted = new SendOrPostCallback(this.OnmdAudioSendOperationCompleted);
			}
			base.InvokeAsync("mdAudioSend", new object[]
			{
				sn,
				pwd,
				title,
				mobile,
				txt,
				content,
				srcnumber,
				stime
			}, this.mdAudioSendOperationCompleted, userState);
		}

		// Token: 0x06001247 RID: 4679 RVA: 0x00158AB0 File Offset: 0x00156CB0
		private void OnmdAudioSendOperationCompleted(object arg)
		{
			if (this.mdAudioSendCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.mdAudioSendCompleted(this, new mdAudioSendCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06001248 RID: 4680 RVA: 0x00158AF8 File Offset: 0x00156CF8
		[SoapDocumentMethod("http://tempuri.org/mdFaxSend", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string mdFaxSend(string sn, string pwd, string title, string mobile, string content, string srcnumber, string stime)
		{
			object[] array = base.Invoke("mdFaxSend", new object[]
			{
				sn,
				pwd,
				title,
				mobile,
				content,
				srcnumber,
				stime
			});
			return (string)array[0];
		}

		// Token: 0x06001249 RID: 4681 RVA: 0x00158B44 File Offset: 0x00156D44
		public void mdFaxSendAsync(string sn, string pwd, string title, string mobile, string content, string srcnumber, string stime)
		{
			this.mdFaxSendAsync(sn, pwd, title, mobile, content, srcnumber, stime, null);
		}

		// Token: 0x0600124A RID: 4682 RVA: 0x00158B64 File Offset: 0x00156D64
		public void mdFaxSendAsync(string sn, string pwd, string title, string mobile, string content, string srcnumber, string stime, object userState)
		{
			if (this.mdFaxSendOperationCompleted == null)
			{
				this.mdFaxSendOperationCompleted = new SendOrPostCallback(this.OnmdFaxSendOperationCompleted);
			}
			base.InvokeAsync("mdFaxSend", new object[]
			{
				sn,
				pwd,
				title,
				mobile,
				content,
				srcnumber,
				stime
			}, this.mdFaxSendOperationCompleted, userState);
		}

		// Token: 0x0600124B RID: 4683 RVA: 0x00158BC8 File Offset: 0x00156DC8
		private void OnmdFaxSendOperationCompleted(object arg)
		{
			if (this.mdFaxSendCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.mdFaxSendCompleted(this, new mdFaxSendCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x0600124C RID: 4684 RVA: 0x00158C10 File Offset: 0x00156E10
		[SoapDocumentMethod("http://tempuri.org/mdMmsReceive", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string mdMmsReceive(string sn, string pwd)
		{
			object[] array = base.Invoke("mdMmsReceive", new object[]
			{
				sn,
				pwd
			});
			return (string)array[0];
		}

		// Token: 0x0600124D RID: 4685 RVA: 0x00158C41 File Offset: 0x00156E41
		public void mdMmsReceiveAsync(string sn, string pwd)
		{
			this.mdMmsReceiveAsync(sn, pwd, null);
		}

		// Token: 0x0600124E RID: 4686 RVA: 0x00158C4C File Offset: 0x00156E4C
		public void mdMmsReceiveAsync(string sn, string pwd, object userState)
		{
			if (this.mdMmsReceiveOperationCompleted == null)
			{
				this.mdMmsReceiveOperationCompleted = new SendOrPostCallback(this.OnmdMmsReceiveOperationCompleted);
			}
			base.InvokeAsync("mdMmsReceive", new object[]
			{
				sn,
				pwd
			}, this.mdMmsReceiveOperationCompleted, userState);
		}

		// Token: 0x0600124F RID: 4687 RVA: 0x00158C98 File Offset: 0x00156E98
		private void OnmdMmsReceiveOperationCompleted(object arg)
		{
			if (this.mdMmsReceiveCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.mdMmsReceiveCompleted(this, new mdMmsReceiveCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06001250 RID: 4688 RVA: 0x00158CE0 File Offset: 0x00156EE0
		[SoapDocumentMethod("http://tempuri.org/MongateCsSpSendSmsNew", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string MongateCsSpSendSmsNew(string userId, string password, string pszMobis, string pszMsg, int iMobiCount, string pszSubPort)
		{
			object[] array = base.Invoke("MongateCsSpSendSmsNew", new object[]
			{
				userId,
				password,
				pszMobis,
				pszMsg,
				iMobiCount,
				pszSubPort
			});
			return (string)array[0];
		}

		// Token: 0x06001251 RID: 4689 RVA: 0x00158D29 File Offset: 0x00156F29
		public void MongateCsSpSendSmsNewAsync(string userId, string password, string pszMobis, string pszMsg, int iMobiCount, string pszSubPort)
		{
			this.MongateCsSpSendSmsNewAsync(userId, password, pszMobis, pszMsg, iMobiCount, pszSubPort, null);
		}

		// Token: 0x06001252 RID: 4690 RVA: 0x00158D3C File Offset: 0x00156F3C
		public void MongateCsSpSendSmsNewAsync(string userId, string password, string pszMobis, string pszMsg, int iMobiCount, string pszSubPort, object userState)
		{
			if (this.MongateCsSpSendSmsNewOperationCompleted == null)
			{
				this.MongateCsSpSendSmsNewOperationCompleted = new SendOrPostCallback(this.OnMongateCsSpSendSmsNewOperationCompleted);
			}
			base.InvokeAsync("MongateCsSpSendSmsNew", new object[]
			{
				userId,
				password,
				pszMobis,
				pszMsg,
				iMobiCount,
				pszSubPort
			}, this.MongateCsSpSendSmsNewOperationCompleted, userState);
		}

		// Token: 0x06001253 RID: 4691 RVA: 0x00158DA0 File Offset: 0x00156FA0
		private void OnMongateCsSpSendSmsNewOperationCompleted(object arg)
		{
			if (this.MongateCsSpSendSmsNewCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.MongateCsSpSendSmsNewCompleted(this, new MongateCsSpSendSmsNewCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06001254 RID: 4692 RVA: 0x00158DE8 File Offset: 0x00156FE8
		[SoapDocumentMethod("http://tempuri.org/MongateCsGetSmsExEx", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string[] MongateCsGetSmsExEx(string userId, string password)
		{
			object[] array = base.Invoke("MongateCsGetSmsExEx", new object[]
			{
				userId,
				password
			});
			return (string[])array[0];
		}

		// Token: 0x06001255 RID: 4693 RVA: 0x00158E19 File Offset: 0x00157019
		public void MongateCsGetSmsExExAsync(string userId, string password)
		{
			this.MongateCsGetSmsExExAsync(userId, password, null);
		}

		// Token: 0x06001256 RID: 4694 RVA: 0x00158E24 File Offset: 0x00157024
		public void MongateCsGetSmsExExAsync(string userId, string password, object userState)
		{
			if (this.MongateCsGetSmsExExOperationCompleted == null)
			{
				this.MongateCsGetSmsExExOperationCompleted = new SendOrPostCallback(this.OnMongateCsGetSmsExExOperationCompleted);
			}
			base.InvokeAsync("MongateCsGetSmsExEx", new object[]
			{
				userId,
				password
			}, this.MongateCsGetSmsExExOperationCompleted, userState);
		}

		// Token: 0x06001257 RID: 4695 RVA: 0x00158E70 File Offset: 0x00157070
		private void OnMongateCsGetSmsExExOperationCompleted(object arg)
		{
			if (this.MongateCsGetSmsExExCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.MongateCsGetSmsExExCompleted(this, new MongateCsGetSmsExExCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06001258 RID: 4696 RVA: 0x00158EB8 File Offset: 0x001570B8
		[SoapDocumentMethod("http://tempuri.org/MongateCsGetStatusReportExEx", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string[] MongateCsGetStatusReportExEx(string userId, string password)
		{
			object[] array = base.Invoke("MongateCsGetStatusReportExEx", new object[]
			{
				userId,
				password
			});
			return (string[])array[0];
		}

		// Token: 0x06001259 RID: 4697 RVA: 0x00158EE9 File Offset: 0x001570E9
		public void MongateCsGetStatusReportExExAsync(string userId, string password)
		{
			this.MongateCsGetStatusReportExExAsync(userId, password, null);
		}

		// Token: 0x0600125A RID: 4698 RVA: 0x00158EF4 File Offset: 0x001570F4
		public void MongateCsGetStatusReportExExAsync(string userId, string password, object userState)
		{
			if (this.MongateCsGetStatusReportExExOperationCompleted == null)
			{
				this.MongateCsGetStatusReportExExOperationCompleted = new SendOrPostCallback(this.OnMongateCsGetStatusReportExExOperationCompleted);
			}
			base.InvokeAsync("MongateCsGetStatusReportExEx", new object[]
			{
				userId,
				password
			}, this.MongateCsGetStatusReportExExOperationCompleted, userState);
		}

		// Token: 0x0600125B RID: 4699 RVA: 0x00158F40 File Offset: 0x00157140
		private void OnMongateCsGetStatusReportExExOperationCompleted(object arg)
		{
			if (this.MongateCsGetStatusReportExExCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.MongateCsGetStatusReportExExCompleted(this, new MongateCsGetStatusReportExExCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x0600125C RID: 4700 RVA: 0x00158F88 File Offset: 0x00157188
		[SoapDocumentMethod("http://tempuri.org/bianliang", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string bianliang(string sn, string pwd, string mobile, string content, string ext, string stime, string rrid, string bcode)
		{
			object[] array = base.Invoke("bianliang", new object[]
			{
				sn,
				pwd,
				mobile,
				content,
				ext,
				stime,
				rrid,
				bcode
			});
			return (string)array[0];
		}

		// Token: 0x0600125D RID: 4701 RVA: 0x00158FD8 File Offset: 0x001571D8
		public void bianliangAsync(string sn, string pwd, string mobile, string content, string ext, string stime, string rrid, string bcode)
		{
			this.bianliangAsync(sn, pwd, mobile, content, ext, stime, rrid, bcode, null);
		}

		// Token: 0x0600125E RID: 4702 RVA: 0x00158FFC File Offset: 0x001571FC
		public void bianliangAsync(string sn, string pwd, string mobile, string content, string ext, string stime, string rrid, string bcode, object userState)
		{
			if (this.bianliangOperationCompleted == null)
			{
				this.bianliangOperationCompleted = new SendOrPostCallback(this.OnbianliangOperationCompleted);
			}
			base.InvokeAsync("bianliang", new object[]
			{
				sn,
				pwd,
				mobile,
				content,
				ext,
				stime,
				rrid,
				bcode
			}, this.bianliangOperationCompleted, userState);
		}

		// Token: 0x0600125F RID: 4703 RVA: 0x00159064 File Offset: 0x00157264
		private void OnbianliangOperationCompleted(object arg)
		{
			if (this.bianliangCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.bianliangCompleted(this, new bianliangCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06001260 RID: 4704 RVA: 0x001590A9 File Offset: 0x001572A9
		public new void CancelAsync(object userState)
		{
			base.CancelAsync(userState);
		}

		// Token: 0x06001261 RID: 4705 RVA: 0x001590B4 File Offset: 0x001572B4
		private bool IsLocalFileSystemWebService(string url)
		{
			if (url == null || url == string.Empty)
			{
				return false;
			}
			Uri uri = new Uri(url);
			return uri.Port >= 1024 && string.Compare(uri.Host, "localHost", StringComparison.OrdinalIgnoreCase) == 0;
		}

		// Token: 0x04002071 RID: 8305
		private SendOrPostCallback SendSMSOperationCompleted;

		// Token: 0x04002072 RID: 8306
		private SendOrPostCallback SendSMS_ROperationCompleted;

		// Token: 0x04002073 RID: 8307
		private SendOrPostCallback SendSMSExOperationCompleted;

		// Token: 0x04002074 RID: 8308
		private SendOrPostCallback SendSMSEx_ROperationCompleted;

		// Token: 0x04002075 RID: 8309
		private SendOrPostCallback UnRegisterOperationCompleted;

		// Token: 0x04002076 RID: 8310
		private SendOrPostCallback ChargUpOperationCompleted;

		// Token: 0x04002077 RID: 8311
		private SendOrPostCallback GetBalanceOperationCompleted;

		// Token: 0x04002078 RID: 8312
		private SendOrPostCallback GetStatusOperationCompleted;

		// Token: 0x04002079 RID: 8313
		private SendOrPostCallback GetCodeOperationCompleted;

		// Token: 0x0400207A RID: 8314
		private SendOrPostCallback UDPPwdOperationCompleted;

		// Token: 0x0400207B RID: 8315
		private SendOrPostCallback UDPSIGNOperationCompleted;

		// Token: 0x0400207C RID: 8316
		private SendOrPostCallback UDPSIGNEXOperationCompleted;

		// Token: 0x0400207D RID: 8317
		private SendOrPostCallback RECSMSOperationCompleted;

		// Token: 0x0400207E RID: 8318
		private SendOrPostCallback RECSMSExOperationCompleted;

		// Token: 0x0400207F RID: 8319
		private SendOrPostCallback RECSMS_UTF8OperationCompleted;

		// Token: 0x04002080 RID: 8320
		private SendOrPostCallback RECSMSEx_UTF8OperationCompleted;

		// Token: 0x04002081 RID: 8321
		private SendOrPostCallback RegisterOperationCompleted;

		// Token: 0x04002082 RID: 8322
		private SendOrPostCallback GetFlagOperationCompleted;

		// Token: 0x04002083 RID: 8323
		private SendOrPostCallback SMSTestOperationCompleted;

		// Token: 0x04002084 RID: 8324
		private SendOrPostCallback TestCodeOperationCompleted;

		// Token: 0x04002085 RID: 8325
		private SendOrPostCallback GetAllInfoOperationCompleted;

		// Token: 0x04002086 RID: 8326
		private SendOrPostCallback GetAllInfo2OperationCompleted;

		// Token: 0x04002087 RID: 8327
		private SendOrPostCallback SetGaoDuanOperationCompleted;

		// Token: 0x04002088 RID: 8328
		private SendOrPostCallback GetGaoDuanOperationCompleted;

		// Token: 0x04002089 RID: 8329
		private SendOrPostCallback mtOperationCompleted;

		// Token: 0x0400208A RID: 8330
		private SendOrPostCallback mdSmsSendOperationCompleted;

		// Token: 0x0400208B RID: 8331
		private SendOrPostCallback mdSmsSend_uOperationCompleted;

		// Token: 0x0400208C RID: 8332
		private SendOrPostCallback mdSmsSend_DESOperationCompleted;

		// Token: 0x0400208D RID: 8333
		private SendOrPostCallback mdSmsSend_AESOperationCompleted;

		// Token: 0x0400208E RID: 8334
		private SendOrPostCallback mdSmsSend_gOperationCompleted;

		// Token: 0x0400208F RID: 8335
		private SendOrPostCallback moOperationCompleted;

		// Token: 0x04002090 RID: 8336
		private SendOrPostCallback mo2OperationCompleted;

		// Token: 0x04002091 RID: 8337
		private SendOrPostCallback reportOperationCompleted;

		// Token: 0x04002092 RID: 8338
		private SendOrPostCallback report2OperationCompleted;

		// Token: 0x04002093 RID: 8339
		private SendOrPostCallback report2DESOperationCompleted;

		// Token: 0x04002094 RID: 8340
		private SendOrPostCallback msgidOperationCompleted;

		// Token: 0x04002095 RID: 8341
		private SendOrPostCallback balanceOperationCompleted;

		// Token: 0x04002096 RID: 8342
		private SendOrPostCallback gxmtOperationCompleted;

		// Token: 0x04002097 RID: 8343
		private SendOrPostCallback fileMTOperationCompleted;

		// Token: 0x04002098 RID: 8344
		private SendOrPostCallback mmsFileMTOperationCompleted;

		// Token: 0x04002099 RID: 8345
		private SendOrPostCallback mdMmsSendOperationCompleted;

		// Token: 0x0400209A RID: 8346
		private SendOrPostCallback mdMmsSend_exOperationCompleted;

		// Token: 0x0400209B RID: 8347
		private SendOrPostCallback mdMmsSend_uexOperationCompleted;

		// Token: 0x0400209C RID: 8348
		private SendOrPostCallback mdMmsSendFOperationCompleted;

		// Token: 0x0400209D RID: 8349
		private SendOrPostCallback mdAudioSendOperationCompleted;

		// Token: 0x0400209E RID: 8350
		private SendOrPostCallback mdFaxSendOperationCompleted;

		// Token: 0x0400209F RID: 8351
		private SendOrPostCallback mdMmsReceiveOperationCompleted;

		// Token: 0x040020A0 RID: 8352
		private SendOrPostCallback MongateCsSpSendSmsNewOperationCompleted;

		// Token: 0x040020A1 RID: 8353
		private SendOrPostCallback MongateCsGetSmsExExOperationCompleted;

		// Token: 0x040020A2 RID: 8354
		private SendOrPostCallback MongateCsGetStatusReportExExOperationCompleted;

		// Token: 0x040020A3 RID: 8355
		private SendOrPostCallback bianliangOperationCompleted;

		// Token: 0x040020A4 RID: 8356
		private bool useDefaultCredentialsSetExplicitly;
	}
}
