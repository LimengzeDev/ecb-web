using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;
using ECB.API.Web.Properties;

namespace ECB.API.Web.cn.entinfo.sdk
{
	// Token: 0x02000090 RID: 144
	[GeneratedCode("System.Web.Services", "4.8.3761.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[WebServiceBinding(Name = "WebServiceSoap", Namespace = "http://tempuri.org/")]
	public class WebService : SoapHttpClientProtocol
	{
		// Token: 0x06000599 RID: 1433 RVA: 0x00089F54 File Offset: 0x00088154
		public WebService()
		{
			this.Url = Settings.Default.ECB_API_Web_cn_entinfo_sdk_WebService;
			if (this.IsLocalFileSystemWebService(this.Url))
			{
				this.UseDefaultCredentials = true;
				this.useDefaultCredentialsSetExplicitly = false;
			}
			else
			{
				this.useDefaultCredentialsSetExplicitly = true;
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x0600059A RID: 1434 RVA: 0x00089FAC File Offset: 0x000881AC
		// (set) Token: 0x0600059B RID: 1435 RVA: 0x00089FC4 File Offset: 0x000881C4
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

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x0600059C RID: 1436 RVA: 0x0008A00C File Offset: 0x0008820C
		// (set) Token: 0x0600059D RID: 1437 RVA: 0x0008A024 File Offset: 0x00088224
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

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x0600059E RID: 1438 RVA: 0x0008A038 File Offset: 0x00088238
		// (remove) Token: 0x0600059F RID: 1439 RVA: 0x0008A074 File Offset: 0x00088274
		public event SendSMSCompletedEventHandler SendSMSCompleted;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x060005A0 RID: 1440 RVA: 0x0008A0B0 File Offset: 0x000882B0
		// (remove) Token: 0x060005A1 RID: 1441 RVA: 0x0008A0EC File Offset: 0x000882EC
		public event SendSMS_RCompletedEventHandler SendSMS_RCompleted;

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x060005A2 RID: 1442 RVA: 0x0008A128 File Offset: 0x00088328
		// (remove) Token: 0x060005A3 RID: 1443 RVA: 0x0008A164 File Offset: 0x00088364
		public event SendSMSExCompletedEventHandler SendSMSExCompleted;

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x060005A4 RID: 1444 RVA: 0x0008A1A0 File Offset: 0x000883A0
		// (remove) Token: 0x060005A5 RID: 1445 RVA: 0x0008A1DC File Offset: 0x000883DC
		public event SendSMSEx_RCompletedEventHandler SendSMSEx_RCompleted;

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x060005A6 RID: 1446 RVA: 0x0008A218 File Offset: 0x00088418
		// (remove) Token: 0x060005A7 RID: 1447 RVA: 0x0008A254 File Offset: 0x00088454
		public event UnRegisterCompletedEventHandler UnRegisterCompleted;

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x060005A8 RID: 1448 RVA: 0x0008A290 File Offset: 0x00088490
		// (remove) Token: 0x060005A9 RID: 1449 RVA: 0x0008A2CC File Offset: 0x000884CC
		public event ChargUpCompletedEventHandler ChargUpCompleted;

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x060005AA RID: 1450 RVA: 0x0008A308 File Offset: 0x00088508
		// (remove) Token: 0x060005AB RID: 1451 RVA: 0x0008A344 File Offset: 0x00088544
		public event GetBalanceCompletedEventHandler GetBalanceCompleted;

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x060005AC RID: 1452 RVA: 0x0008A380 File Offset: 0x00088580
		// (remove) Token: 0x060005AD RID: 1453 RVA: 0x0008A3BC File Offset: 0x000885BC
		public event GetStatusCompletedEventHandler GetStatusCompleted;

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x060005AE RID: 1454 RVA: 0x0008A3F8 File Offset: 0x000885F8
		// (remove) Token: 0x060005AF RID: 1455 RVA: 0x0008A434 File Offset: 0x00088634
		public event GetCodeCompletedEventHandler GetCodeCompleted;

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x060005B0 RID: 1456 RVA: 0x0008A470 File Offset: 0x00088670
		// (remove) Token: 0x060005B1 RID: 1457 RVA: 0x0008A4AC File Offset: 0x000886AC
		public event UDPPwdCompletedEventHandler UDPPwdCompleted;

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x060005B2 RID: 1458 RVA: 0x0008A4E8 File Offset: 0x000886E8
		// (remove) Token: 0x060005B3 RID: 1459 RVA: 0x0008A524 File Offset: 0x00088724
		public event UDPSIGNCompletedEventHandler UDPSIGNCompleted;

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x060005B4 RID: 1460 RVA: 0x0008A560 File Offset: 0x00088760
		// (remove) Token: 0x060005B5 RID: 1461 RVA: 0x0008A59C File Offset: 0x0008879C
		public event UDPSIGNEXCompletedEventHandler UDPSIGNEXCompleted;

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x060005B6 RID: 1462 RVA: 0x0008A5D8 File Offset: 0x000887D8
		// (remove) Token: 0x060005B7 RID: 1463 RVA: 0x0008A614 File Offset: 0x00088814
		public event RECSMSCompletedEventHandler RECSMSCompleted;

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x060005B8 RID: 1464 RVA: 0x0008A650 File Offset: 0x00088850
		// (remove) Token: 0x060005B9 RID: 1465 RVA: 0x0008A68C File Offset: 0x0008888C
		public event RECSMSExCompletedEventHandler RECSMSExCompleted;

		// Token: 0x1400000F RID: 15
		// (add) Token: 0x060005BA RID: 1466 RVA: 0x0008A6C8 File Offset: 0x000888C8
		// (remove) Token: 0x060005BB RID: 1467 RVA: 0x0008A704 File Offset: 0x00088904
		public event RECSMS_UTF8CompletedEventHandler RECSMS_UTF8Completed;

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x060005BC RID: 1468 RVA: 0x0008A740 File Offset: 0x00088940
		// (remove) Token: 0x060005BD RID: 1469 RVA: 0x0008A77C File Offset: 0x0008897C
		public event RECSMSEx_UTF8CompletedEventHandler RECSMSEx_UTF8Completed;

		// Token: 0x14000011 RID: 17
		// (add) Token: 0x060005BE RID: 1470 RVA: 0x0008A7B8 File Offset: 0x000889B8
		// (remove) Token: 0x060005BF RID: 1471 RVA: 0x0008A7F4 File Offset: 0x000889F4
		public event RegisterCompletedEventHandler RegisterCompleted;

		// Token: 0x14000012 RID: 18
		// (add) Token: 0x060005C0 RID: 1472 RVA: 0x0008A830 File Offset: 0x00088A30
		// (remove) Token: 0x060005C1 RID: 1473 RVA: 0x0008A86C File Offset: 0x00088A6C
		public event GetFlagCompletedEventHandler GetFlagCompleted;

		// Token: 0x14000013 RID: 19
		// (add) Token: 0x060005C2 RID: 1474 RVA: 0x0008A8A8 File Offset: 0x00088AA8
		// (remove) Token: 0x060005C3 RID: 1475 RVA: 0x0008A8E4 File Offset: 0x00088AE4
		public event SMSTestCompletedEventHandler SMSTestCompleted;

		// Token: 0x14000014 RID: 20
		// (add) Token: 0x060005C4 RID: 1476 RVA: 0x0008A920 File Offset: 0x00088B20
		// (remove) Token: 0x060005C5 RID: 1477 RVA: 0x0008A95C File Offset: 0x00088B5C
		public event TestCodeCompletedEventHandler TestCodeCompleted;

		// Token: 0x14000015 RID: 21
		// (add) Token: 0x060005C6 RID: 1478 RVA: 0x0008A998 File Offset: 0x00088B98
		// (remove) Token: 0x060005C7 RID: 1479 RVA: 0x0008A9D4 File Offset: 0x00088BD4
		public event GetAllInfoCompletedEventHandler GetAllInfoCompleted;

		// Token: 0x14000016 RID: 22
		// (add) Token: 0x060005C8 RID: 1480 RVA: 0x0008AA10 File Offset: 0x00088C10
		// (remove) Token: 0x060005C9 RID: 1481 RVA: 0x0008AA4C File Offset: 0x00088C4C
		public event GetAllInfo2CompletedEventHandler GetAllInfo2Completed;

		// Token: 0x14000017 RID: 23
		// (add) Token: 0x060005CA RID: 1482 RVA: 0x0008AA88 File Offset: 0x00088C88
		// (remove) Token: 0x060005CB RID: 1483 RVA: 0x0008AAC4 File Offset: 0x00088CC4
		public event SetGaoDuanCompletedEventHandler SetGaoDuanCompleted;

		// Token: 0x14000018 RID: 24
		// (add) Token: 0x060005CC RID: 1484 RVA: 0x0008AB00 File Offset: 0x00088D00
		// (remove) Token: 0x060005CD RID: 1485 RVA: 0x0008AB3C File Offset: 0x00088D3C
		public event GetGaoDuanCompletedEventHandler GetGaoDuanCompleted;

		// Token: 0x14000019 RID: 25
		// (add) Token: 0x060005CE RID: 1486 RVA: 0x0008AB78 File Offset: 0x00088D78
		// (remove) Token: 0x060005CF RID: 1487 RVA: 0x0008ABB4 File Offset: 0x00088DB4
		public event mtCompletedEventHandler mtCompleted;

		// Token: 0x1400001A RID: 26
		// (add) Token: 0x060005D0 RID: 1488 RVA: 0x0008ABF0 File Offset: 0x00088DF0
		// (remove) Token: 0x060005D1 RID: 1489 RVA: 0x0008AC2C File Offset: 0x00088E2C
		public event mdSmsSendCompletedEventHandler mdSmsSendCompleted;

		// Token: 0x1400001B RID: 27
		// (add) Token: 0x060005D2 RID: 1490 RVA: 0x0008AC68 File Offset: 0x00088E68
		// (remove) Token: 0x060005D3 RID: 1491 RVA: 0x0008ACA4 File Offset: 0x00088EA4
		public event mdSmsSend_uCompletedEventHandler mdSmsSend_uCompleted;

		// Token: 0x1400001C RID: 28
		// (add) Token: 0x060005D4 RID: 1492 RVA: 0x0008ACE0 File Offset: 0x00088EE0
		// (remove) Token: 0x060005D5 RID: 1493 RVA: 0x0008AD1C File Offset: 0x00088F1C
		public event mdSmsSend_DESCompletedEventHandler mdSmsSend_DESCompleted;

		// Token: 0x1400001D RID: 29
		// (add) Token: 0x060005D6 RID: 1494 RVA: 0x0008AD58 File Offset: 0x00088F58
		// (remove) Token: 0x060005D7 RID: 1495 RVA: 0x0008AD94 File Offset: 0x00088F94
		public event mdSmsSend_AESCompletedEventHandler mdSmsSend_AESCompleted;

		// Token: 0x1400001E RID: 30
		// (add) Token: 0x060005D8 RID: 1496 RVA: 0x0008ADD0 File Offset: 0x00088FD0
		// (remove) Token: 0x060005D9 RID: 1497 RVA: 0x0008AE0C File Offset: 0x0008900C
		public event mdSmsSend_gCompletedEventHandler mdSmsSend_gCompleted;

		// Token: 0x1400001F RID: 31
		// (add) Token: 0x060005DA RID: 1498 RVA: 0x0008AE48 File Offset: 0x00089048
		// (remove) Token: 0x060005DB RID: 1499 RVA: 0x0008AE84 File Offset: 0x00089084
		public event moCompletedEventHandler moCompleted;

		// Token: 0x14000020 RID: 32
		// (add) Token: 0x060005DC RID: 1500 RVA: 0x0008AEC0 File Offset: 0x000890C0
		// (remove) Token: 0x060005DD RID: 1501 RVA: 0x0008AEFC File Offset: 0x000890FC
		public event mo2CompletedEventHandler mo2Completed;

		// Token: 0x14000021 RID: 33
		// (add) Token: 0x060005DE RID: 1502 RVA: 0x0008AF38 File Offset: 0x00089138
		// (remove) Token: 0x060005DF RID: 1503 RVA: 0x0008AF74 File Offset: 0x00089174
		public event reportCompletedEventHandler reportCompleted;

		// Token: 0x14000022 RID: 34
		// (add) Token: 0x060005E0 RID: 1504 RVA: 0x0008AFB0 File Offset: 0x000891B0
		// (remove) Token: 0x060005E1 RID: 1505 RVA: 0x0008AFEC File Offset: 0x000891EC
		public event report2CompletedEventHandler report2Completed;

		// Token: 0x14000023 RID: 35
		// (add) Token: 0x060005E2 RID: 1506 RVA: 0x0008B028 File Offset: 0x00089228
		// (remove) Token: 0x060005E3 RID: 1507 RVA: 0x0008B064 File Offset: 0x00089264
		public event report2DESCompletedEventHandler report2DESCompleted;

		// Token: 0x14000024 RID: 36
		// (add) Token: 0x060005E4 RID: 1508 RVA: 0x0008B0A0 File Offset: 0x000892A0
		// (remove) Token: 0x060005E5 RID: 1509 RVA: 0x0008B0DC File Offset: 0x000892DC
		public event msgidCompletedEventHandler msgidCompleted;

		// Token: 0x14000025 RID: 37
		// (add) Token: 0x060005E6 RID: 1510 RVA: 0x0008B118 File Offset: 0x00089318
		// (remove) Token: 0x060005E7 RID: 1511 RVA: 0x0008B154 File Offset: 0x00089354
		public event balanceCompletedEventHandler balanceCompleted;

		// Token: 0x14000026 RID: 38
		// (add) Token: 0x060005E8 RID: 1512 RVA: 0x0008B190 File Offset: 0x00089390
		// (remove) Token: 0x060005E9 RID: 1513 RVA: 0x0008B1CC File Offset: 0x000893CC
		public event gxmtCompletedEventHandler gxmtCompleted;

		// Token: 0x14000027 RID: 39
		// (add) Token: 0x060005EA RID: 1514 RVA: 0x0008B208 File Offset: 0x00089408
		// (remove) Token: 0x060005EB RID: 1515 RVA: 0x0008B244 File Offset: 0x00089444
		public event fileMTCompletedEventHandler fileMTCompleted;

		// Token: 0x14000028 RID: 40
		// (add) Token: 0x060005EC RID: 1516 RVA: 0x0008B280 File Offset: 0x00089480
		// (remove) Token: 0x060005ED RID: 1517 RVA: 0x0008B2BC File Offset: 0x000894BC
		public event mmsFileMTCompletedEventHandler mmsFileMTCompleted;

		// Token: 0x14000029 RID: 41
		// (add) Token: 0x060005EE RID: 1518 RVA: 0x0008B2F8 File Offset: 0x000894F8
		// (remove) Token: 0x060005EF RID: 1519 RVA: 0x0008B334 File Offset: 0x00089534
		public event mdMmsSendCompletedEventHandler mdMmsSendCompleted;

		// Token: 0x1400002A RID: 42
		// (add) Token: 0x060005F0 RID: 1520 RVA: 0x0008B370 File Offset: 0x00089570
		// (remove) Token: 0x060005F1 RID: 1521 RVA: 0x0008B3AC File Offset: 0x000895AC
		public event mdMmsSend_exCompletedEventHandler mdMmsSend_exCompleted;

		// Token: 0x1400002B RID: 43
		// (add) Token: 0x060005F2 RID: 1522 RVA: 0x0008B3E8 File Offset: 0x000895E8
		// (remove) Token: 0x060005F3 RID: 1523 RVA: 0x0008B424 File Offset: 0x00089624
		public event mdMmsSend_uexCompletedEventHandler mdMmsSend_uexCompleted;

		// Token: 0x1400002C RID: 44
		// (add) Token: 0x060005F4 RID: 1524 RVA: 0x0008B460 File Offset: 0x00089660
		// (remove) Token: 0x060005F5 RID: 1525 RVA: 0x0008B49C File Offset: 0x0008969C
		public event mdMmsSendFCompletedEventHandler mdMmsSendFCompleted;

		// Token: 0x1400002D RID: 45
		// (add) Token: 0x060005F6 RID: 1526 RVA: 0x0008B4D8 File Offset: 0x000896D8
		// (remove) Token: 0x060005F7 RID: 1527 RVA: 0x0008B514 File Offset: 0x00089714
		public event mdAudioSendCompletedEventHandler mdAudioSendCompleted;

		// Token: 0x1400002E RID: 46
		// (add) Token: 0x060005F8 RID: 1528 RVA: 0x0008B550 File Offset: 0x00089750
		// (remove) Token: 0x060005F9 RID: 1529 RVA: 0x0008B58C File Offset: 0x0008978C
		public event mdFaxSendCompletedEventHandler mdFaxSendCompleted;

		// Token: 0x1400002F RID: 47
		// (add) Token: 0x060005FA RID: 1530 RVA: 0x0008B5C8 File Offset: 0x000897C8
		// (remove) Token: 0x060005FB RID: 1531 RVA: 0x0008B604 File Offset: 0x00089804
		public event mdMmsReceiveCompletedEventHandler mdMmsReceiveCompleted;

		// Token: 0x14000030 RID: 48
		// (add) Token: 0x060005FC RID: 1532 RVA: 0x0008B640 File Offset: 0x00089840
		// (remove) Token: 0x060005FD RID: 1533 RVA: 0x0008B67C File Offset: 0x0008987C
		public event MongateCsSpSendSmsNewCompletedEventHandler MongateCsSpSendSmsNewCompleted;

		// Token: 0x14000031 RID: 49
		// (add) Token: 0x060005FE RID: 1534 RVA: 0x0008B6B8 File Offset: 0x000898B8
		// (remove) Token: 0x060005FF RID: 1535 RVA: 0x0008B6F4 File Offset: 0x000898F4
		public event MongateCsGetSmsExExCompletedEventHandler MongateCsGetSmsExExCompleted;

		// Token: 0x14000032 RID: 50
		// (add) Token: 0x06000600 RID: 1536 RVA: 0x0008B730 File Offset: 0x00089930
		// (remove) Token: 0x06000601 RID: 1537 RVA: 0x0008B76C File Offset: 0x0008996C
		public event MongateCsGetStatusReportExExCompletedEventHandler MongateCsGetStatusReportExExCompleted;

		// Token: 0x14000033 RID: 51
		// (add) Token: 0x06000602 RID: 1538 RVA: 0x0008B7A8 File Offset: 0x000899A8
		// (remove) Token: 0x06000603 RID: 1539 RVA: 0x0008B7E4 File Offset: 0x000899E4
		public event bianliangCompletedEventHandler bianliangCompleted;

		// Token: 0x06000604 RID: 1540 RVA: 0x0008B820 File Offset: 0x00089A20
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

		// Token: 0x06000605 RID: 1541 RVA: 0x0008B85F File Offset: 0x00089A5F
		public void SendSMSAsync(string sn, string pwd, string mobile, string content)
		{
			this.SendSMSAsync(sn, pwd, mobile, content, null);
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x0008B870 File Offset: 0x00089A70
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

		// Token: 0x06000607 RID: 1543 RVA: 0x0008B8D0 File Offset: 0x00089AD0
		private void OnSendSMSOperationCompleted(object arg)
		{
			if (this.SendSMSCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.SendSMSCompleted(this, new SendSMSCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x0008B920 File Offset: 0x00089B20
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

		// Token: 0x06000609 RID: 1545 RVA: 0x0008B964 File Offset: 0x00089B64
		public void SendSMS_RAsync(string sn, string pwd, string mobile, string content, string rrid)
		{
			this.SendSMS_RAsync(sn, pwd, mobile, content, rrid, null);
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x0008B978 File Offset: 0x00089B78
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

		// Token: 0x0600060B RID: 1547 RVA: 0x0008B9DC File Offset: 0x00089BDC
		private void OnSendSMS_ROperationCompleted(object arg)
		{
			if (this.SendSMS_RCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.SendSMS_RCompleted(this, new SendSMS_RCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x0600060C RID: 1548 RVA: 0x0008BA2C File Offset: 0x00089C2C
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

		// Token: 0x0600060D RID: 1549 RVA: 0x0008BA70 File Offset: 0x00089C70
		public void SendSMSExAsync(string sn, string pwd, string mobile, string content, string subcode)
		{
			this.SendSMSExAsync(sn, pwd, mobile, content, subcode, null);
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x0008BA84 File Offset: 0x00089C84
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

		// Token: 0x0600060F RID: 1551 RVA: 0x0008BAE8 File Offset: 0x00089CE8
		private void OnSendSMSExOperationCompleted(object arg)
		{
			if (this.SendSMSExCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.SendSMSExCompleted(this, new SendSMSExCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06000610 RID: 1552 RVA: 0x0008BB38 File Offset: 0x00089D38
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

		// Token: 0x06000611 RID: 1553 RVA: 0x0008BB81 File Offset: 0x00089D81
		public void SendSMSEx_RAsync(string sn, string pwd, string mobile, string content, string subcode, string rrid)
		{
			this.SendSMSEx_RAsync(sn, pwd, mobile, content, subcode, rrid, null);
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x0008BB98 File Offset: 0x00089D98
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

		// Token: 0x06000613 RID: 1555 RVA: 0x0008BC04 File Offset: 0x00089E04
		private void OnSendSMSEx_ROperationCompleted(object arg)
		{
			if (this.SendSMSEx_RCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.SendSMSEx_RCompleted(this, new SendSMSEx_RCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06000614 RID: 1556 RVA: 0x0008BC54 File Offset: 0x00089E54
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

		// Token: 0x06000615 RID: 1557 RVA: 0x0008BC8A File Offset: 0x00089E8A
		public void UnRegisterAsync(string sn, string pwd)
		{
			this.UnRegisterAsync(sn, pwd, null);
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x0008BC98 File Offset: 0x00089E98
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

		// Token: 0x06000617 RID: 1559 RVA: 0x0008BCF0 File Offset: 0x00089EF0
		private void OnUnRegisterOperationCompleted(object arg)
		{
			if (this.UnRegisterCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.UnRegisterCompleted(this, new UnRegisterCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x0008BD40 File Offset: 0x00089F40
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

		// Token: 0x06000619 RID: 1561 RVA: 0x0008BD7F File Offset: 0x00089F7F
		public void ChargUpAsync(string sn, string pwd, string cardno, string cardpwd)
		{
			this.ChargUpAsync(sn, pwd, cardno, cardpwd, null);
		}

		// Token: 0x0600061A RID: 1562 RVA: 0x0008BD90 File Offset: 0x00089F90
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

		// Token: 0x0600061B RID: 1563 RVA: 0x0008BDF0 File Offset: 0x00089FF0
		private void OnChargUpOperationCompleted(object arg)
		{
			if (this.ChargUpCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.ChargUpCompleted(this, new ChargUpCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x0008BE40 File Offset: 0x0008A040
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

		// Token: 0x0600061D RID: 1565 RVA: 0x0008BE76 File Offset: 0x0008A076
		public void GetBalanceAsync(string sn, string pwd)
		{
			this.GetBalanceAsync(sn, pwd, null);
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x0008BE84 File Offset: 0x0008A084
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

		// Token: 0x0600061F RID: 1567 RVA: 0x0008BEDC File Offset: 0x0008A0DC
		private void OnGetBalanceOperationCompleted(object arg)
		{
			if (this.GetBalanceCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetBalanceCompleted(this, new GetBalanceCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x0008BF2C File Offset: 0x0008A12C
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

		// Token: 0x06000621 RID: 1569 RVA: 0x0008BF62 File Offset: 0x0008A162
		public void GetStatusAsync(string sn, string pwd)
		{
			this.GetStatusAsync(sn, pwd, null);
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x0008BF70 File Offset: 0x0008A170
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

		// Token: 0x06000623 RID: 1571 RVA: 0x0008BFC8 File Offset: 0x0008A1C8
		private void OnGetStatusOperationCompleted(object arg)
		{
			if (this.GetStatusCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetStatusCompleted(this, new GetStatusCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x0008C018 File Offset: 0x0008A218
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

		// Token: 0x06000625 RID: 1573 RVA: 0x0008C04E File Offset: 0x0008A24E
		public void GetCodeAsync(string sn, string pwd)
		{
			this.GetCodeAsync(sn, pwd, null);
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x0008C05C File Offset: 0x0008A25C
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

		// Token: 0x06000627 RID: 1575 RVA: 0x0008C0B4 File Offset: 0x0008A2B4
		private void OnGetCodeOperationCompleted(object arg)
		{
			if (this.GetCodeCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetCodeCompleted(this, new GetCodeCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x0008C104 File Offset: 0x0008A304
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

		// Token: 0x06000629 RID: 1577 RVA: 0x0008C13E File Offset: 0x0008A33E
		public void UDPPwdAsync(string sn, string pwd, string newpwd)
		{
			this.UDPPwdAsync(sn, pwd, newpwd, null);
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x0008C14C File Offset: 0x0008A34C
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

		// Token: 0x0600062B RID: 1579 RVA: 0x0008C1A8 File Offset: 0x0008A3A8
		private void OnUDPPwdOperationCompleted(object arg)
		{
			if (this.UDPPwdCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.UDPPwdCompleted(this, new UDPPwdCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x0008C1F8 File Offset: 0x0008A3F8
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

		// Token: 0x0600062D RID: 1581 RVA: 0x0008C232 File Offset: 0x0008A432
		public void UDPSIGNAsync(string sn, string pwd, string sign)
		{
			this.UDPSIGNAsync(sn, pwd, sign, null);
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x0008C240 File Offset: 0x0008A440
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

		// Token: 0x0600062F RID: 1583 RVA: 0x0008C29C File Offset: 0x0008A49C
		private void OnUDPSIGNOperationCompleted(object arg)
		{
			if (this.UDPSIGNCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.UDPSIGNCompleted(this, new UDPSIGNCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06000630 RID: 1584 RVA: 0x0008C2EC File Offset: 0x0008A4EC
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

		// Token: 0x06000631 RID: 1585 RVA: 0x0008C330 File Offset: 0x0008A530
		public void UDPSIGNEXAsync(string sn, string pwd, string subcode, string sign, string comName)
		{
			this.UDPSIGNEXAsync(sn, pwd, subcode, sign, comName, null);
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x0008C344 File Offset: 0x0008A544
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

		// Token: 0x06000633 RID: 1587 RVA: 0x0008C3A8 File Offset: 0x0008A5A8
		private void OnUDPSIGNEXOperationCompleted(object arg)
		{
			if (this.UDPSIGNEXCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.UDPSIGNEXCompleted(this, new UDPSIGNEXCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x0008C3F8 File Offset: 0x0008A5F8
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

		// Token: 0x06000635 RID: 1589 RVA: 0x0008C42E File Offset: 0x0008A62E
		public void RECSMSAsync(string sn, string pwd)
		{
			this.RECSMSAsync(sn, pwd, null);
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x0008C43C File Offset: 0x0008A63C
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

		// Token: 0x06000637 RID: 1591 RVA: 0x0008C494 File Offset: 0x0008A694
		private void OnRECSMSOperationCompleted(object arg)
		{
			if (this.RECSMSCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.RECSMSCompleted(this, new RECSMSCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x0008C4E4 File Offset: 0x0008A6E4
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

		// Token: 0x06000639 RID: 1593 RVA: 0x0008C51E File Offset: 0x0008A71E
		public void RECSMSExAsync(string sn, string pwd, string subcode)
		{
			this.RECSMSExAsync(sn, pwd, subcode, null);
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x0008C52C File Offset: 0x0008A72C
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

		// Token: 0x0600063B RID: 1595 RVA: 0x0008C588 File Offset: 0x0008A788
		private void OnRECSMSExOperationCompleted(object arg)
		{
			if (this.RECSMSExCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.RECSMSExCompleted(this, new RECSMSExCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x0008C5D8 File Offset: 0x0008A7D8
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

		// Token: 0x0600063D RID: 1597 RVA: 0x0008C60E File Offset: 0x0008A80E
		public void RECSMS_UTF8Async(string sn, string pwd)
		{
			this.RECSMS_UTF8Async(sn, pwd, null);
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x0008C61C File Offset: 0x0008A81C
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

		// Token: 0x0600063F RID: 1599 RVA: 0x0008C674 File Offset: 0x0008A874
		private void OnRECSMS_UTF8OperationCompleted(object arg)
		{
			if (this.RECSMS_UTF8Completed != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.RECSMS_UTF8Completed(this, new RECSMS_UTF8CompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x0008C6C4 File Offset: 0x0008A8C4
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

		// Token: 0x06000641 RID: 1601 RVA: 0x0008C6FE File Offset: 0x0008A8FE
		public void RECSMSEx_UTF8Async(string sn, string pwd, string subcode)
		{
			this.RECSMSEx_UTF8Async(sn, pwd, subcode, null);
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x0008C70C File Offset: 0x0008A90C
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

		// Token: 0x06000643 RID: 1603 RVA: 0x0008C768 File Offset: 0x0008A968
		private void OnRECSMSEx_UTF8OperationCompleted(object arg)
		{
			if (this.RECSMSEx_UTF8Completed != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.RECSMSEx_UTF8Completed(this, new RECSMSEx_UTF8CompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x0008C7B8 File Offset: 0x0008A9B8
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

		// Token: 0x06000645 RID: 1605 RVA: 0x0008C830 File Offset: 0x0008AA30
		public void RegisterAsync(string sn, string pwd, string province, string city, string trade, string entname, string linkman, string phone, string mobile, string email, string fax, string address, string postcode, string sign)
		{
			this.RegisterAsync(sn, pwd, province, city, trade, entname, linkman, phone, mobile, email, fax, address, postcode, sign, null);
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x0008C860 File Offset: 0x0008AA60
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

		// Token: 0x06000647 RID: 1607 RVA: 0x0008C8F8 File Offset: 0x0008AAF8
		private void OnRegisterOperationCompleted(object arg)
		{
			if (this.RegisterCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.RegisterCompleted(this, new RegisterCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x0008C948 File Offset: 0x0008AB48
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

		// Token: 0x06000649 RID: 1609 RVA: 0x0008C97E File Offset: 0x0008AB7E
		public void GetFlagAsync(string sn, string pwd)
		{
			this.GetFlagAsync(sn, pwd, null);
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x0008C98C File Offset: 0x0008AB8C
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

		// Token: 0x0600064B RID: 1611 RVA: 0x0008C9E4 File Offset: 0x0008ABE4
		private void OnGetFlagOperationCompleted(object arg)
		{
			if (this.GetFlagCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetFlagCompleted(this, new GetFlagCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x0008CA34 File Offset: 0x0008AC34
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

		// Token: 0x0600064D RID: 1613 RVA: 0x0008CA6E File Offset: 0x0008AC6E
		public void SMSTestAsync(string sn, string pwd, string mobile)
		{
			this.SMSTestAsync(sn, pwd, mobile, null);
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x0008CA7C File Offset: 0x0008AC7C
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

		// Token: 0x0600064F RID: 1615 RVA: 0x0008CAD8 File Offset: 0x0008ACD8
		private void OnSMSTestOperationCompleted(object arg)
		{
			if (this.SMSTestCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.SMSTestCompleted(this, new SMSTestCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x0008CB28 File Offset: 0x0008AD28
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

		// Token: 0x06000651 RID: 1617 RVA: 0x0008CB62 File Offset: 0x0008AD62
		public void TestCodeAsync(string content, string code, string type)
		{
			this.TestCodeAsync(content, code, type, null);
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x0008CB70 File Offset: 0x0008AD70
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

		// Token: 0x06000653 RID: 1619 RVA: 0x0008CBCC File Offset: 0x0008ADCC
		private void OnTestCodeOperationCompleted(object arg)
		{
			if (this.TestCodeCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.TestCodeCompleted(this, new TestCodeCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x0008CC1C File Offset: 0x0008AE1C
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

		// Token: 0x06000655 RID: 1621 RVA: 0x0008CC52 File Offset: 0x0008AE52
		public void GetAllInfoAsync(string sn, string pwd)
		{
			this.GetAllInfoAsync(sn, pwd, null);
		}

		// Token: 0x06000656 RID: 1622 RVA: 0x0008CC60 File Offset: 0x0008AE60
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

		// Token: 0x06000657 RID: 1623 RVA: 0x0008CCB8 File Offset: 0x0008AEB8
		private void OnGetAllInfoOperationCompleted(object arg)
		{
			if (this.GetAllInfoCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetAllInfoCompleted(this, new GetAllInfoCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06000658 RID: 1624 RVA: 0x0008CD08 File Offset: 0x0008AF08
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

		// Token: 0x06000659 RID: 1625 RVA: 0x0008CD47 File Offset: 0x0008AF47
		public void GetAllInfo2Async(string sn, string pwd, string ver, string oem)
		{
			this.GetAllInfo2Async(sn, pwd, ver, oem, null);
		}

		// Token: 0x0600065A RID: 1626 RVA: 0x0008CD58 File Offset: 0x0008AF58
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

		// Token: 0x0600065B RID: 1627 RVA: 0x0008CDB8 File Offset: 0x0008AFB8
		private void OnGetAllInfo2OperationCompleted(object arg)
		{
			if (this.GetAllInfo2Completed != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetAllInfo2Completed(this, new GetAllInfo2CompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x0008CE08 File Offset: 0x0008B008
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

		// Token: 0x0600065D RID: 1629 RVA: 0x0008CE42 File Offset: 0x0008B042
		public void SetGaoDuanAsync(string sn, string pwd, string gd)
		{
			this.SetGaoDuanAsync(sn, pwd, gd, null);
		}

		// Token: 0x0600065E RID: 1630 RVA: 0x0008CE50 File Offset: 0x0008B050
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

		// Token: 0x0600065F RID: 1631 RVA: 0x0008CEAC File Offset: 0x0008B0AC
		private void OnSetGaoDuanOperationCompleted(object arg)
		{
			if (this.SetGaoDuanCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.SetGaoDuanCompleted(this, new SetGaoDuanCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x0008CEFC File Offset: 0x0008B0FC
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

		// Token: 0x06000661 RID: 1633 RVA: 0x0008CF32 File Offset: 0x0008B132
		public void GetGaoDuanAsync(string sn, string pwd)
		{
			this.GetGaoDuanAsync(sn, pwd, null);
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x0008CF40 File Offset: 0x0008B140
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

		// Token: 0x06000663 RID: 1635 RVA: 0x0008CF98 File Offset: 0x0008B198
		private void OnGetGaoDuanOperationCompleted(object arg)
		{
			if (this.GetGaoDuanCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.GetGaoDuanCompleted(this, new GetGaoDuanCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x0008CFE8 File Offset: 0x0008B1E8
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

		// Token: 0x06000665 RID: 1637 RVA: 0x0008D038 File Offset: 0x0008B238
		public void mtAsync(string sn, string pwd, string mobile, string content, string ext, string stime, string rrid)
		{
			this.mtAsync(sn, pwd, mobile, content, ext, stime, rrid, null);
		}

		// Token: 0x06000666 RID: 1638 RVA: 0x0008D05C File Offset: 0x0008B25C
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

		// Token: 0x06000667 RID: 1639 RVA: 0x0008D0CC File Offset: 0x0008B2CC
		private void OnmtOperationCompleted(object arg)
		{
			if (this.mtCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.mtCompleted(this, new mtCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06000668 RID: 1640 RVA: 0x0008D11C File Offset: 0x0008B31C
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

		// Token: 0x06000669 RID: 1641 RVA: 0x0008D16C File Offset: 0x0008B36C
		public void mdSmsSendAsync(string sn, string pwd, string mobile, string content, string ext, string stime, string rrid)
		{
			this.mdSmsSendAsync(sn, pwd, mobile, content, ext, stime, rrid, null);
		}

		// Token: 0x0600066A RID: 1642 RVA: 0x0008D190 File Offset: 0x0008B390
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

		// Token: 0x0600066B RID: 1643 RVA: 0x0008D200 File Offset: 0x0008B400
		private void OnmdSmsSendOperationCompleted(object arg)
		{
			if (this.mdSmsSendCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.mdSmsSendCompleted(this, new mdSmsSendCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x0008D250 File Offset: 0x0008B450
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

		// Token: 0x0600066D RID: 1645 RVA: 0x0008D2A0 File Offset: 0x0008B4A0
		public void mdSmsSend_uAsync(string sn, string pwd, string mobile, string content, string ext, string stime, string rrid)
		{
			this.mdSmsSend_uAsync(sn, pwd, mobile, content, ext, stime, rrid, null);
		}

		// Token: 0x0600066E RID: 1646 RVA: 0x0008D2C4 File Offset: 0x0008B4C4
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

		// Token: 0x0600066F RID: 1647 RVA: 0x0008D334 File Offset: 0x0008B534
		private void OnmdSmsSend_uOperationCompleted(object arg)
		{
			if (this.mdSmsSend_uCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.mdSmsSend_uCompleted(this, new mdSmsSend_uCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06000670 RID: 1648 RVA: 0x0008D384 File Offset: 0x0008B584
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

		// Token: 0x06000671 RID: 1649 RVA: 0x0008D3D4 File Offset: 0x0008B5D4
		public void mdSmsSend_DESAsync(string sn, string pwd, string mobile, string content, string ext, string stime, string rrid)
		{
			this.mdSmsSend_DESAsync(sn, pwd, mobile, content, ext, stime, rrid, null);
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x0008D3F8 File Offset: 0x0008B5F8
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

		// Token: 0x06000673 RID: 1651 RVA: 0x0008D468 File Offset: 0x0008B668
		private void OnmdSmsSend_DESOperationCompleted(object arg)
		{
			if (this.mdSmsSend_DESCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.mdSmsSend_DESCompleted(this, new mdSmsSend_DESCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x0008D4B8 File Offset: 0x0008B6B8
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

		// Token: 0x06000675 RID: 1653 RVA: 0x0008D508 File Offset: 0x0008B708
		public void mdSmsSend_AESAsync(string sn, string pwd, string mobile, string content, string ext, string stime, string rrid)
		{
			this.mdSmsSend_AESAsync(sn, pwd, mobile, content, ext, stime, rrid, null);
		}

		// Token: 0x06000676 RID: 1654 RVA: 0x0008D52C File Offset: 0x0008B72C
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

		// Token: 0x06000677 RID: 1655 RVA: 0x0008D59C File Offset: 0x0008B79C
		private void OnmdSmsSend_AESOperationCompleted(object arg)
		{
			if (this.mdSmsSend_AESCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.mdSmsSend_AESCompleted(this, new mdSmsSend_AESCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06000678 RID: 1656 RVA: 0x0008D5EC File Offset: 0x0008B7EC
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

		// Token: 0x06000679 RID: 1657 RVA: 0x0008D63C File Offset: 0x0008B83C
		public void mdSmsSend_gAsync(string sn, string pwd, string mobile, string content, string ext, string stime, string rrid)
		{
			this.mdSmsSend_gAsync(sn, pwd, mobile, content, ext, stime, rrid, null);
		}

		// Token: 0x0600067A RID: 1658 RVA: 0x0008D660 File Offset: 0x0008B860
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

		// Token: 0x0600067B RID: 1659 RVA: 0x0008D6D0 File Offset: 0x0008B8D0
		private void OnmdSmsSend_gOperationCompleted(object arg)
		{
			if (this.mdSmsSend_gCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.mdSmsSend_gCompleted(this, new mdSmsSend_gCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x0600067C RID: 1660 RVA: 0x0008D720 File Offset: 0x0008B920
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

		// Token: 0x0600067D RID: 1661 RVA: 0x0008D756 File Offset: 0x0008B956
		public void moAsync(string sn, string pwd)
		{
			this.moAsync(sn, pwd, null);
		}

		// Token: 0x0600067E RID: 1662 RVA: 0x0008D764 File Offset: 0x0008B964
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

		// Token: 0x0600067F RID: 1663 RVA: 0x0008D7BC File Offset: 0x0008B9BC
		private void OnmoOperationCompleted(object arg)
		{
			if (this.moCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.moCompleted(this, new moCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x0008D80C File Offset: 0x0008BA0C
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

		// Token: 0x06000681 RID: 1665 RVA: 0x0008D84B File Offset: 0x0008BA4B
		public void mo2Async(string sn, string pwd, int maxID)
		{
			this.mo2Async(sn, pwd, maxID, null);
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x0008D85C File Offset: 0x0008BA5C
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

		// Token: 0x06000683 RID: 1667 RVA: 0x0008D8BC File Offset: 0x0008BABC
		private void Onmo2OperationCompleted(object arg)
		{
			if (this.mo2Completed != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.mo2Completed(this, new mo2CompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x0008D90C File Offset: 0x0008BB0C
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

		// Token: 0x06000685 RID: 1669 RVA: 0x0008D94B File Offset: 0x0008BB4B
		public void reportAsync(string sn, string pwd, long maxid)
		{
			this.reportAsync(sn, pwd, maxid, null);
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x0008D95C File Offset: 0x0008BB5C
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

		// Token: 0x06000687 RID: 1671 RVA: 0x0008D9BC File Offset: 0x0008BBBC
		private void OnreportOperationCompleted(object arg)
		{
			if (this.reportCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.reportCompleted(this, new reportCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06000688 RID: 1672 RVA: 0x0008DA0C File Offset: 0x0008BC0C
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

		// Token: 0x06000689 RID: 1673 RVA: 0x0008DA50 File Offset: 0x0008BC50
		public void report2Async(string sn, string pwd, long maxid, string rrid)
		{
			this.report2Async(sn, pwd, maxid, rrid, null);
		}

		// Token: 0x0600068A RID: 1674 RVA: 0x0008DA60 File Offset: 0x0008BC60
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

		// Token: 0x0600068B RID: 1675 RVA: 0x0008DAC4 File Offset: 0x0008BCC4
		private void Onreport2OperationCompleted(object arg)
		{
			if (this.report2Completed != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.report2Completed(this, new report2CompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x0008DB14 File Offset: 0x0008BD14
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

		// Token: 0x0600068D RID: 1677 RVA: 0x0008DB58 File Offset: 0x0008BD58
		public void report2DESAsync(string sn, string pwd, long maxid, string rrid)
		{
			this.report2DESAsync(sn, pwd, maxid, rrid, null);
		}

		// Token: 0x0600068E RID: 1678 RVA: 0x0008DB68 File Offset: 0x0008BD68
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

		// Token: 0x0600068F RID: 1679 RVA: 0x0008DBCC File Offset: 0x0008BDCC
		private void Onreport2DESOperationCompleted(object arg)
		{
			if (this.report2DESCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.report2DESCompleted(this, new report2DESCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06000690 RID: 1680 RVA: 0x0008DC1C File Offset: 0x0008BE1C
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

		// Token: 0x06000691 RID: 1681 RVA: 0x0008DC52 File Offset: 0x0008BE52
		public void msgidAsync(string sn, string pwd)
		{
			this.msgidAsync(sn, pwd, null);
		}

		// Token: 0x06000692 RID: 1682 RVA: 0x0008DC60 File Offset: 0x0008BE60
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

		// Token: 0x06000693 RID: 1683 RVA: 0x0008DCB8 File Offset: 0x0008BEB8
		private void OnmsgidOperationCompleted(object arg)
		{
			if (this.msgidCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.msgidCompleted(this, new msgidCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x0008DD08 File Offset: 0x0008BF08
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

		// Token: 0x06000695 RID: 1685 RVA: 0x0008DD3E File Offset: 0x0008BF3E
		public void balanceAsync(string sn, string pwd)
		{
			this.balanceAsync(sn, pwd, null);
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x0008DD4C File Offset: 0x0008BF4C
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

		// Token: 0x06000697 RID: 1687 RVA: 0x0008DDA4 File Offset: 0x0008BFA4
		private void OnbalanceOperationCompleted(object arg)
		{
			if (this.balanceCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.balanceCompleted(this, new balanceCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x0008DDF4 File Offset: 0x0008BFF4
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

		// Token: 0x06000699 RID: 1689 RVA: 0x0008DE44 File Offset: 0x0008C044
		public void gxmtAsync(string sn, string pwd, string mobile, string content, string ext, string stime, string rrid)
		{
			this.gxmtAsync(sn, pwd, mobile, content, ext, stime, rrid, null);
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x0008DE68 File Offset: 0x0008C068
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

		// Token: 0x0600069B RID: 1691 RVA: 0x0008DED8 File Offset: 0x0008C0D8
		private void OngxmtOperationCompleted(object arg)
		{
			if (this.gxmtCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.gxmtCompleted(this, new gxmtCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x0008DF28 File Offset: 0x0008C128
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

		// Token: 0x0600069D RID: 1693 RVA: 0x0008DF8C File Offset: 0x0008C18C
		public void fileMTAsync(string sn, string pwd, string fname, string rrid, int sort, int total, int ftype, string content)
		{
			this.fileMTAsync(sn, pwd, fname, rrid, sort, total, ftype, content, null);
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x0008DFB0 File Offset: 0x0008C1B0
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

		// Token: 0x0600069F RID: 1695 RVA: 0x0008E034 File Offset: 0x0008C234
		private void OnfileMTOperationCompleted(object arg)
		{
			if (this.fileMTCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.fileMTCompleted(this, new fileMTCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x0008E084 File Offset: 0x0008C284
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

		// Token: 0x060006A1 RID: 1697 RVA: 0x0008E0C3 File Offset: 0x0008C2C3
		public void mmsFileMTAsync(string sn, string pwd, string rrid, string content)
		{
			this.mmsFileMTAsync(sn, pwd, rrid, content, null);
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x0008E0D4 File Offset: 0x0008C2D4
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

		// Token: 0x060006A3 RID: 1699 RVA: 0x0008E134 File Offset: 0x0008C334
		private void OnmmsFileMTOperationCompleted(object arg)
		{
			if (this.mmsFileMTCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.mmsFileMTCompleted(this, new mmsFileMTCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x0008E184 File Offset: 0x0008C384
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

		// Token: 0x060006A5 RID: 1701 RVA: 0x0008E1CD File Offset: 0x0008C3CD
		public void mdMmsSendAsync(string sn, string pwd, string title, string mobile, string content, string stime)
		{
			this.mdMmsSendAsync(sn, pwd, title, mobile, content, stime, null);
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x0008E1E4 File Offset: 0x0008C3E4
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

		// Token: 0x060006A7 RID: 1703 RVA: 0x0008E250 File Offset: 0x0008C450
		private void OnmdMmsSendOperationCompleted(object arg)
		{
			if (this.mdMmsSendCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.mdMmsSendCompleted(this, new mdMmsSendCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x060006A8 RID: 1704 RVA: 0x0008E2A0 File Offset: 0x0008C4A0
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

		// Token: 0x060006A9 RID: 1705 RVA: 0x0008E2F0 File Offset: 0x0008C4F0
		public void mdMmsSend_exAsync(string sn, string pwd, string title, string mobile, string content, string stime, string ext)
		{
			this.mdMmsSend_exAsync(sn, pwd, title, mobile, content, stime, ext, null);
		}

		// Token: 0x060006AA RID: 1706 RVA: 0x0008E314 File Offset: 0x0008C514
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

		// Token: 0x060006AB RID: 1707 RVA: 0x0008E384 File Offset: 0x0008C584
		private void OnmdMmsSend_exOperationCompleted(object arg)
		{
			if (this.mdMmsSend_exCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.mdMmsSend_exCompleted(this, new mdMmsSend_exCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x060006AC RID: 1708 RVA: 0x0008E3D4 File Offset: 0x0008C5D4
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

		// Token: 0x060006AD RID: 1709 RVA: 0x0008E424 File Offset: 0x0008C624
		public void mdMmsSend_uexAsync(string sn, string pwd, string title, string mobile, string content, string stime, string ext)
		{
			this.mdMmsSend_uexAsync(sn, pwd, title, mobile, content, stime, ext, null);
		}

		// Token: 0x060006AE RID: 1710 RVA: 0x0008E448 File Offset: 0x0008C648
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

		// Token: 0x060006AF RID: 1711 RVA: 0x0008E4B8 File Offset: 0x0008C6B8
		private void OnmdMmsSend_uexOperationCompleted(object arg)
		{
			if (this.mdMmsSend_uexCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.mdMmsSend_uexCompleted(this, new mdMmsSend_uexCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x060006B0 RID: 1712 RVA: 0x0008E508 File Offset: 0x0008C708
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

		// Token: 0x060006B1 RID: 1713 RVA: 0x0008E54C File Offset: 0x0008C74C
		public void mdMmsSendFAsync(string sn, string pwd, string mobile, string content, string stime)
		{
			this.mdMmsSendFAsync(sn, pwd, mobile, content, stime, null);
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x0008E560 File Offset: 0x0008C760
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

		// Token: 0x060006B3 RID: 1715 RVA: 0x0008E5C4 File Offset: 0x0008C7C4
		private void OnmdMmsSendFOperationCompleted(object arg)
		{
			if (this.mdMmsSendFCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.mdMmsSendFCompleted(this, new mdMmsSendFCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x060006B4 RID: 1716 RVA: 0x0008E614 File Offset: 0x0008C814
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

		// Token: 0x060006B5 RID: 1717 RVA: 0x0008E668 File Offset: 0x0008C868
		public void mdAudioSendAsync(string sn, string pwd, string title, string mobile, string txt, string content, string srcnumber, string stime)
		{
			this.mdAudioSendAsync(sn, pwd, title, mobile, txt, content, srcnumber, stime, null);
		}

		// Token: 0x060006B6 RID: 1718 RVA: 0x0008E68C File Offset: 0x0008C88C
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

		// Token: 0x060006B7 RID: 1719 RVA: 0x0008E700 File Offset: 0x0008C900
		private void OnmdAudioSendOperationCompleted(object arg)
		{
			if (this.mdAudioSendCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.mdAudioSendCompleted(this, new mdAudioSendCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x060006B8 RID: 1720 RVA: 0x0008E750 File Offset: 0x0008C950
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

		// Token: 0x060006B9 RID: 1721 RVA: 0x0008E7A0 File Offset: 0x0008C9A0
		public void mdFaxSendAsync(string sn, string pwd, string title, string mobile, string content, string srcnumber, string stime)
		{
			this.mdFaxSendAsync(sn, pwd, title, mobile, content, srcnumber, stime, null);
		}

		// Token: 0x060006BA RID: 1722 RVA: 0x0008E7C4 File Offset: 0x0008C9C4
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

		// Token: 0x060006BB RID: 1723 RVA: 0x0008E834 File Offset: 0x0008CA34
		private void OnmdFaxSendOperationCompleted(object arg)
		{
			if (this.mdFaxSendCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.mdFaxSendCompleted(this, new mdFaxSendCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x060006BC RID: 1724 RVA: 0x0008E884 File Offset: 0x0008CA84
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

		// Token: 0x060006BD RID: 1725 RVA: 0x0008E8BA File Offset: 0x0008CABA
		public void mdMmsReceiveAsync(string sn, string pwd)
		{
			this.mdMmsReceiveAsync(sn, pwd, null);
		}

		// Token: 0x060006BE RID: 1726 RVA: 0x0008E8C8 File Offset: 0x0008CAC8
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

		// Token: 0x060006BF RID: 1727 RVA: 0x0008E920 File Offset: 0x0008CB20
		private void OnmdMmsReceiveOperationCompleted(object arg)
		{
			if (this.mdMmsReceiveCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.mdMmsReceiveCompleted(this, new mdMmsReceiveCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x060006C0 RID: 1728 RVA: 0x0008E970 File Offset: 0x0008CB70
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

		// Token: 0x060006C1 RID: 1729 RVA: 0x0008E9BE File Offset: 0x0008CBBE
		public void MongateCsSpSendSmsNewAsync(string userId, string password, string pszMobis, string pszMsg, int iMobiCount, string pszSubPort)
		{
			this.MongateCsSpSendSmsNewAsync(userId, password, pszMobis, pszMsg, iMobiCount, pszSubPort, null);
		}

		// Token: 0x060006C2 RID: 1730 RVA: 0x0008E9D4 File Offset: 0x0008CBD4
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

		// Token: 0x060006C3 RID: 1731 RVA: 0x0008EA44 File Offset: 0x0008CC44
		private void OnMongateCsSpSendSmsNewOperationCompleted(object arg)
		{
			if (this.MongateCsSpSendSmsNewCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.MongateCsSpSendSmsNewCompleted(this, new MongateCsSpSendSmsNewCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x060006C4 RID: 1732 RVA: 0x0008EA94 File Offset: 0x0008CC94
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

		// Token: 0x060006C5 RID: 1733 RVA: 0x0008EACA File Offset: 0x0008CCCA
		public void MongateCsGetSmsExExAsync(string userId, string password)
		{
			this.MongateCsGetSmsExExAsync(userId, password, null);
		}

		// Token: 0x060006C6 RID: 1734 RVA: 0x0008EAD8 File Offset: 0x0008CCD8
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

		// Token: 0x060006C7 RID: 1735 RVA: 0x0008EB30 File Offset: 0x0008CD30
		private void OnMongateCsGetSmsExExOperationCompleted(object arg)
		{
			if (this.MongateCsGetSmsExExCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.MongateCsGetSmsExExCompleted(this, new MongateCsGetSmsExExCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x060006C8 RID: 1736 RVA: 0x0008EB80 File Offset: 0x0008CD80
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

		// Token: 0x060006C9 RID: 1737 RVA: 0x0008EBB6 File Offset: 0x0008CDB6
		public void MongateCsGetStatusReportExExAsync(string userId, string password)
		{
			this.MongateCsGetStatusReportExExAsync(userId, password, null);
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x0008EBC4 File Offset: 0x0008CDC4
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

		// Token: 0x060006CB RID: 1739 RVA: 0x0008EC1C File Offset: 0x0008CE1C
		private void OnMongateCsGetStatusReportExExOperationCompleted(object arg)
		{
			if (this.MongateCsGetStatusReportExExCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.MongateCsGetStatusReportExExCompleted(this, new MongateCsGetStatusReportExExCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x0008EC6C File Offset: 0x0008CE6C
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

		// Token: 0x060006CD RID: 1741 RVA: 0x0008ECC0 File Offset: 0x0008CEC0
		public void bianliangAsync(string sn, string pwd, string mobile, string content, string ext, string stime, string rrid, string bcode)
		{
			this.bianliangAsync(sn, pwd, mobile, content, ext, stime, rrid, bcode, null);
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x0008ECE4 File Offset: 0x0008CEE4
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

		// Token: 0x060006CF RID: 1743 RVA: 0x0008ED58 File Offset: 0x0008CF58
		private void OnbianliangOperationCompleted(object arg)
		{
			if (this.bianliangCompleted != null)
			{
				InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
				this.bianliangCompleted(this, new bianliangCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
			}
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x0008EDA6 File Offset: 0x0008CFA6
		public new void CancelAsync(object userState)
		{
			base.CancelAsync(userState);
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x0008EDB4 File Offset: 0x0008CFB4
		private bool IsLocalFileSystemWebService(string url)
		{
			bool result;
			if (url == null || url == string.Empty)
			{
				result = false;
			}
			else
			{
				Uri uri = new Uri(url);
				result = (uri.Port >= 1024 && string.Compare(uri.Host, "localHost", StringComparison.OrdinalIgnoreCase) == 0);
			}
			return result;
		}

		// Token: 0x040002E8 RID: 744
		private SendOrPostCallback SendSMSOperationCompleted;

		// Token: 0x040002E9 RID: 745
		private SendOrPostCallback SendSMS_ROperationCompleted;

		// Token: 0x040002EA RID: 746
		private SendOrPostCallback SendSMSExOperationCompleted;

		// Token: 0x040002EB RID: 747
		private SendOrPostCallback SendSMSEx_ROperationCompleted;

		// Token: 0x040002EC RID: 748
		private SendOrPostCallback UnRegisterOperationCompleted;

		// Token: 0x040002ED RID: 749
		private SendOrPostCallback ChargUpOperationCompleted;

		// Token: 0x040002EE RID: 750
		private SendOrPostCallback GetBalanceOperationCompleted;

		// Token: 0x040002EF RID: 751
		private SendOrPostCallback GetStatusOperationCompleted;

		// Token: 0x040002F0 RID: 752
		private SendOrPostCallback GetCodeOperationCompleted;

		// Token: 0x040002F1 RID: 753
		private SendOrPostCallback UDPPwdOperationCompleted;

		// Token: 0x040002F2 RID: 754
		private SendOrPostCallback UDPSIGNOperationCompleted;

		// Token: 0x040002F3 RID: 755
		private SendOrPostCallback UDPSIGNEXOperationCompleted;

		// Token: 0x040002F4 RID: 756
		private SendOrPostCallback RECSMSOperationCompleted;

		// Token: 0x040002F5 RID: 757
		private SendOrPostCallback RECSMSExOperationCompleted;

		// Token: 0x040002F6 RID: 758
		private SendOrPostCallback RECSMS_UTF8OperationCompleted;

		// Token: 0x040002F7 RID: 759
		private SendOrPostCallback RECSMSEx_UTF8OperationCompleted;

		// Token: 0x040002F8 RID: 760
		private SendOrPostCallback RegisterOperationCompleted;

		// Token: 0x040002F9 RID: 761
		private SendOrPostCallback GetFlagOperationCompleted;

		// Token: 0x040002FA RID: 762
		private SendOrPostCallback SMSTestOperationCompleted;

		// Token: 0x040002FB RID: 763
		private SendOrPostCallback TestCodeOperationCompleted;

		// Token: 0x040002FC RID: 764
		private SendOrPostCallback GetAllInfoOperationCompleted;

		// Token: 0x040002FD RID: 765
		private SendOrPostCallback GetAllInfo2OperationCompleted;

		// Token: 0x040002FE RID: 766
		private SendOrPostCallback SetGaoDuanOperationCompleted;

		// Token: 0x040002FF RID: 767
		private SendOrPostCallback GetGaoDuanOperationCompleted;

		// Token: 0x04000300 RID: 768
		private SendOrPostCallback mtOperationCompleted;

		// Token: 0x04000301 RID: 769
		private SendOrPostCallback mdSmsSendOperationCompleted;

		// Token: 0x04000302 RID: 770
		private SendOrPostCallback mdSmsSend_uOperationCompleted;

		// Token: 0x04000303 RID: 771
		private SendOrPostCallback mdSmsSend_DESOperationCompleted;

		// Token: 0x04000304 RID: 772
		private SendOrPostCallback mdSmsSend_AESOperationCompleted;

		// Token: 0x04000305 RID: 773
		private SendOrPostCallback mdSmsSend_gOperationCompleted;

		// Token: 0x04000306 RID: 774
		private SendOrPostCallback moOperationCompleted;

		// Token: 0x04000307 RID: 775
		private SendOrPostCallback mo2OperationCompleted;

		// Token: 0x04000308 RID: 776
		private SendOrPostCallback reportOperationCompleted;

		// Token: 0x04000309 RID: 777
		private SendOrPostCallback report2OperationCompleted;

		// Token: 0x0400030A RID: 778
		private SendOrPostCallback report2DESOperationCompleted;

		// Token: 0x0400030B RID: 779
		private SendOrPostCallback msgidOperationCompleted;

		// Token: 0x0400030C RID: 780
		private SendOrPostCallback balanceOperationCompleted;

		// Token: 0x0400030D RID: 781
		private SendOrPostCallback gxmtOperationCompleted;

		// Token: 0x0400030E RID: 782
		private SendOrPostCallback fileMTOperationCompleted;

		// Token: 0x0400030F RID: 783
		private SendOrPostCallback mmsFileMTOperationCompleted;

		// Token: 0x04000310 RID: 784
		private SendOrPostCallback mdMmsSendOperationCompleted;

		// Token: 0x04000311 RID: 785
		private SendOrPostCallback mdMmsSend_exOperationCompleted;

		// Token: 0x04000312 RID: 786
		private SendOrPostCallback mdMmsSend_uexOperationCompleted;

		// Token: 0x04000313 RID: 787
		private SendOrPostCallback mdMmsSendFOperationCompleted;

		// Token: 0x04000314 RID: 788
		private SendOrPostCallback mdAudioSendOperationCompleted;

		// Token: 0x04000315 RID: 789
		private SendOrPostCallback mdFaxSendOperationCompleted;

		// Token: 0x04000316 RID: 790
		private SendOrPostCallback mdMmsReceiveOperationCompleted;

		// Token: 0x04000317 RID: 791
		private SendOrPostCallback MongateCsSpSendSmsNewOperationCompleted;

		// Token: 0x04000318 RID: 792
		private SendOrPostCallback MongateCsGetSmsExExOperationCompleted;

		// Token: 0x04000319 RID: 793
		private SendOrPostCallback MongateCsGetStatusReportExExOperationCompleted;

		// Token: 0x0400031A RID: 794
		private SendOrPostCallback bianliangOperationCompleted;

		// Token: 0x0400031B RID: 795
		private bool useDefaultCredentialsSetExplicitly;
	}
}
