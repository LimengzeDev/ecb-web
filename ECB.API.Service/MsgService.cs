using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.ServiceProcess;
using System.Text;
using System.Threading;
using System.Timers;
using com.igetui.api.openservice.igetui.template;
using ECB.API.BLL;
using ECB.API.Common;
using ECB.API.Model;
using Fleck;
using Getui;
using log4net;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SuperSocket.SocketBase;
using SuperSocket.SocketBase.Config;
using SuperSocket.WebSocket;
using XingeApp;
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Call;

namespace ECB.API.Service
{
	// Token: 0x02000002 RID: 2
	public class MsgService : ServiceBase
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public MsgService()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002164 File Offset: 0x00000364
		protected override void OnStart(string[] args)
		{
			try
			{
				base.OnStart(args);
				this.SocketStart();
				MsgService.log.Debug("WebSocket服务器端启动！");
				this.UpdateUserDictionary();
				MsgService.log.Debug("更新总户集完成！");
				this.WebSocketStart();
				this.ApiSocketStart();
			}
			catch (Exception ex)
			{
				MsgService.log.Error("ApiSocketStart出错！" + ex.ToString());
			}
			ApiMsg _msgInfo = new ApiMsg();
			MsgService.log.Debug(JsonConvert.SerializeObject(_msgInfo));
			System.Timers.Timer _timerSystem = new System.Timers.Timer();
			_timerSystem.Interval = 60000.0;
			_timerSystem.Elapsed += this.TimerSystemEvent;
			_timerSystem.Enabled = true;
			_timerSystem.AutoReset = true;
		}

		// Token: 0x06000003 RID: 3 RVA: 0x0000223C File Offset: 0x0000043C
		protected override void OnStop()
		{
			MsgService.log.Debug("WebSocket服务器端停止！");
			this.WebSocketStop();
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002256 File Offset: 0x00000456
		protected override void OnShutdown()
		{
			MsgService.log.Debug("WebSocket服务器端电脑关闭了！");
			this.WebSocketStop();
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002270 File Offset: 0x00000470
		protected override void OnPause()
		{
			MsgService.log.Debug("WebSocket服务器端暂停了！");
			this.WebSocketStop();
		}

		// Token: 0x06000006 RID: 6 RVA: 0x0000228A File Offset: 0x0000048A
		protected override void OnContinue()
		{
			base.OnContinue();
			MsgService.log.Debug("WebSocket服务器端继续运行了！");
			this.WebSocketStart();
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000022AC File Offset: 0x000004AC
		protected override bool OnPowerEvent(PowerBroadcastStatus powerStatus)
		{
			return base.OnPowerEvent(powerStatus);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000022C8 File Offset: 0x000004C8
		public void SocketStart()
		{
			SocketServer server = new SocketServer();
			server.HandleRecMsg = delegate(string msg, SocketConnection client, SocketServer theServer)
			{
				MsgService.log.Error("Socket处理从客户端收到的消息" + msg + " \n 客户端:" + client._socket.RemoteEndPoint.ToString());
				bool flag = msg.IndexOf("5AA8") == 0;
				if (flag)
				{
					string Sn = msg.Substring(8, 2);
					bool flag2 = !this.WGDictionary.ContainsKey(client._socket.RemoteEndPoint.ToString());
					if (flag2)
					{
						MsgService.log.Error("不缺在客户端:" + client._socket.RemoteEndPoint.ToString());
					}
					else
					{
						string WGSno = this.WGDictionary[client._socket.RemoteEndPoint.ToString()];
						DataTable dtPlace = this.bllPlace.GetList(1, "WGSno='" + WGSno + "'", "ID").Tables[0];
						string data = msg.Substring(10);
						for (int i = 0; i < data.Length / 34; i++)
						{
							string Vno = data.Substring(i * 34, 2);
							string Cno = data.Substring(i * 34 + 2, 14).TrimStart(new char[]
							{
								'0'
							});
							int Rssi = Convert.ToInt32(data.Substring(i * 34 + 16, 2), 16);
							string Status = data.Substring(i * 34 + 18, 2);
							DateTime datetime = DateTime.MinValue;
							bool hexToNow = this.GetHexToNow(data.Substring(i * 34 + 20, 14), ref datetime);
							if (hexToNow)
							{
								bool flag3 = dtPlace.Rows.Count > 0;
								if (flag3)
								{
									ECB.API.Model.ecb_iccard_bind modelCard = this.bllCard.GetModel(Cno);
									bool flag4 = modelCard != null;
									if (flag4)
									{
										DataRow[] drPlace = dtPlace.Select("ColumnId=" + modelCard.ColumnId.ToString());
										bool flag5 = drPlace.Length != 0;
										if (flag5)
										{
											ECB.API.Model.ecb_WGRecord model = new ECB.API.Model.ecb_WGRecord();
											model.Rssi = Rssi.ToString();
											model.SignTime = new DateTime?(datetime);
											model.UserId = modelCard.UserId;
											model.ColumnId = new int?(modelCard.ColumnId);
											model.ColumnPath = modelCard.ColumnPath;
											model.CardNo = Cno;
											model.PlaceId = new Guid(drPlace[0]["Id"].ToString());
											model.Vno = Vno;
											model.WGSno = WGSno;
											model.Status = Status;
											this.bllWGRecord.Add(model);
										}
									}
								}
							}
							else
							{
								MsgService.log.Error("时间格式有误:" + data.Substring(i * 34 + 20, 14));
							}
						}
						client.Send(client.GetSendByte("A8", Sn));
					}
				}
				else
				{
					bool flag6 = msg.IndexOf("5AA2") == 0;
					if (flag6)
					{
						byte[] data2 = client.strToToHexByte(msg);
						client.Send(data2);
					}
					else
					{
						bool flag7 = msg.IndexOf("5AA4") == 0;
						if (flag7)
						{
							bool flag8 = msg.Length > 8;
							if (flag8)
							{
								string Sno = this.GetSno(msg.Substring(0, msg.Length - 4).Substring(8));
								Dictionary<string, string> wgdictionary = this.WGDictionary;
								lock (wgdictionary)
								{
									bool flag10 = this.WGDictionary.ContainsKey(client._socket.RemoteEndPoint.ToString());
									if (flag10)
									{
										this.WGDictionary[client._socket.RemoteEndPoint.ToString()] = Sno;
									}
									else
									{
										this.WGDictionary.Add(client._socket.RemoteEndPoint.ToString(), Sno);
									}
								}
								client.Send(client.GetSendByte("A3", this.GetNowToHex()));
							}
						}
					}
				}
			};
			server.HandleServerStarted = delegate(SocketServer theServer)
			{
				MsgService.log.Error("Socket处理服务器启动后事件");
			};
			server.HandleNewClientConnected = delegate(SocketServer theServer, SocketConnection theCon)
			{
				MsgService.log.Error("Socket处理新的客户端连接后的事件");
			};
			server.HandleClientClose = delegate(SocketConnection theCon, SocketServer theServer)
			{
				MsgService.log.Error("Socket处理客户端连接关闭后的事件");
				Dictionary<string, string> wgdictionary = this.WGDictionary;
				lock (wgdictionary)
				{
					bool flag2 = this.WGDictionary.ContainsKey(theCon._socket.RemoteEndPoint.ToString());
					if (flag2)
					{
						this.WGDictionary.Remove(theCon._socket.RemoteEndPoint.ToString());
					}
				}
			};
			server.HandleSendMsg = delegate(byte[] bytes, SocketConnection theCon, SocketServer theServer)
			{
				MsgService.log.Error("Socket发送数据:" + theCon.byteToHexStr(bytes));
			};
			server.HandleException = delegate(Exception ex)
			{
				MsgService.log.Error("Socket处理异常：" + ex.Message);
			};
			server.HandleSendException = delegate(Exception ex)
			{
				MsgService.log.Error("Socket发送消息处理异常：" + ex.Message);
			};
			server.StartException = delegate(Exception ex)
			{
				MsgService.log.Error("Socket服务启动失败：" + ex.Message);
			};
			server.StartServer();
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000023F0 File Offset: 0x000005F0
		public string GetNowToHex()
		{
			string year = Convert.ToString(DateTime.Now.Year, 16).PadLeft(4, '0');
			string month = Convert.ToString(DateTime.Now.Month, 16).PadLeft(2, '0');
			string day = Convert.ToString(DateTime.Now.Day, 16).PadLeft(2, '0');
			string hour = Convert.ToString(DateTime.Now.Hour, 16).PadLeft(2, '0');
			string min = Convert.ToString(DateTime.Now.Minute, 16).PadLeft(2, '0');
			string second = Convert.ToString(DateTime.Now.Second, 16).PadLeft(2, '0');
			return string.Concat(new string[]
			{
				year,
				month,
				day,
				hour,
				min,
				second
			});
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000024E0 File Offset: 0x000006E0
		public bool GetHexToNow(string HexDate, ref DateTime dt)
		{
			bool Success = false;
			bool flag = HexDate.Length == 14;
			if (flag)
			{
				string year = Convert.ToInt32(HexDate.Substring(0, 4), 16).ToString();
				string month = Convert.ToInt32(HexDate.Substring(4, 2), 16).ToString();
				string day = Convert.ToInt32(HexDate.Substring(6, 2), 16).ToString();
				string hour = Convert.ToInt32(HexDate.Substring(8, 2), 16).ToString();
				string min = Convert.ToInt32(HexDate.Substring(10, 2), 16).ToString();
				string second = Convert.ToInt32(HexDate.Substring(12, 2), 16).ToString();
				dt = Convert.ToDateTime(string.Concat(new string[]
				{
					year,
					"-",
					month,
					"-",
					day,
					" ",
					hour,
					":",
					min,
					":",
					second
				}));
				Success = true;
			}
			return Success;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002608 File Offset: 0x00000808
		public string GetSno(string strAscii)
		{
			byte[] buff = new byte[strAscii.Length / 2];
			int index = 0;
			for (int i = 0; i < strAscii.Length; i += 2)
			{
				bool flag = strAscii.Substring(i, 2) == "00";
				if (flag)
				{
					break;
				}
				buff[index] = Convert.ToByte(strAscii.Substring(i, 2), 16);
				index++;
			}
			return Encoding.Default.GetString(buff).TrimEnd("\0".ToCharArray());
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002698 File Offset: 0x00000898
		public void UpdateUserDictionary()
		{
			DataSet ds = this.bll_msg_receive.GetAllUser();
			MsgService.log.Debug("总用户数:" + ds.Tables[0].Rows.Count.ToString());
			bool flag = ds != null && ds.Tables[0].Rows.Count > 0;
			if (flag)
			{
				UserInfo _userInfo = new UserInfo();
				DataRowCollection drc = ds.Tables[0].Rows;
				foreach (object obj in drc)
				{
					DataRow dr = (DataRow)obj;
					Dictionary<string, UserInfo> userDictionary = this.UserDictionary;
					lock (userDictionary)
					{
						string _UserId = dr["UserId"].ToString().ToLower();
						_userInfo = JsonHelper.JsonToObject<UserInfo>(dr["UserInfo"].ToString());
						bool flag3 = !this.UserDictionary.ContainsKey(_UserId);
						if (flag3)
						{
							this.UserDictionary.Add(_UserId, _userInfo);
						}
						else
						{
							this.UserDictionary[_UserId] = _userInfo;
						}
					}
				}
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x0000281C File Offset: 0x00000A1C
		public void WebSocketStart()
		{
			try
			{
				string _webSorketIp = ConfigHelper.GetConfigString("WebSorketIp");
				int _webSorketPort = ConfigHelper.GetConfigInt("WebSorketPort");
				this.ws = new SuperSocket.WebSocket.WebSocketServer();
				ServerConfig _serverConfig = new ServerConfig();
				_serverConfig.Name = "SuperWebSocket";
				_serverConfig.Ip = _webSorketIp;
				_serverConfig.Port = _webSorketPort;
				_serverConfig.MaxConnectionNumber = 1000;
				_serverConfig.ClearIdleSessionInterval = 120;
				_serverConfig.ClearIdleSession = true;
				_serverConfig.MaxRequestLength = 10000000;
				_serverConfig.IdleSessionTimeOut = 300;
				bool flag = !this.ws.Setup(_serverConfig, null, null, null, null, null);
				if (flag)
				{
					MsgService.log.Error(string.Format("WebSocket设置侦听地址失败:{0}:{1}", this.ws.Config.Ip, this.ws.Config.Port));
				}
				else
				{
					bool flag2 = !this.ws.Start();
					if (flag2)
					{
						MsgService.log.Error(string.Format("WebSocket启动侦听失败:{0}:{1}", this.ws.Config.Ip, this.ws.Config.Port));
					}
					else
					{
						MsgService.log.Error(string.Format("WebSocket启动侦听成功:{0}:{1}", this.ws.Config.Ip, this.ws.Config.Port));
						this.ws.NewSessionConnected += this.ws_NewSessionConnected;
						this.ws.SessionClosed += this.ws_SessionClosed;
						this.ws.NewDataReceived += MsgService.Ws_NewDataReceived;
						this.ws.NewMessageReceived += this.ws_NewMessageReceived;
					}
				}
			}
			catch (Exception ex)
			{
				MsgService.log.Error(string.Format("WebSocket启动侦听过程发生错误:{0}", ex.Message));
				this.OnStop();
			}
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002A38 File Offset: 0x00000C38
		private static void Ws_NewDataReceived(WebSocketSession session, byte[] value)
		{
			MsgService.log.DebugFormat("数据传入 id：{0}", session.SessionID);
			string str = Encoding.UTF8.GetString(value);
			MsgService.log.DebugFormat("数据传入 id：{0},value:{1}", session.SessionID, str);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002A80 File Offset: 0x00000C80
		public void WebSocketStop()
		{
			bool flag = this.ws != null;
			if (flag)
			{
				this.ws.Stop();
				MsgService.log.Debug("WebSocket停止侦听！");
			}
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002AB9 File Offset: 0x00000CB9
		private void ws_NewSessionConnected(WebSocketSession session)
		{
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002ABC File Offset: 0x00000CBC
		private void ws_NewMessageReceived(WebSocketSession session, string value)
		{
			MsgService.<>c__DisplayClass41_0 CS$<>8__locals1 = new MsgService.<>c__DisplayClass41_0();
			CS$<>8__locals1.session = session;
			CS$<>8__locals1._msgInfo = new MsgInfo<object>();
			try
			{
				CS$<>8__locals1._msgInfo = (MsgInfo<object>)JsonHelper.JsonToObject2<MsgInfo<object>>(value);
			}
			catch (Exception)
			{
				MsgService.log.Info(string.Format("收到数据异常  来自： SessionID:{1} 数据:{0}", value, CS$<>8__locals1.session.SessionID));
			}
			int _ecbmode = 0;
			string action = CS$<>8__locals1._msgInfo.Action;
			string text = action;
			uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
			if (num <= 2617640269U)
			{
				if (num <= 835524784U)
				{
					if (num <= 375255177U)
					{
						if (num != 127855576U)
						{
							if (num == 375255177U)
							{
								if (text == "ping")
								{
									this.SendMsgToUser(CS$<>8__locals1.session.SessionID, "心跳回应", "live");
								}
							}
						}
						else if (text == "reBoot")
						{
							CS$<>8__locals1.ids = CS$<>8__locals1._msgInfo.Info.ToString().Split(new char[]
							{
								'|'
							}, StringSplitOptions.RemoveEmptyEntries);
							bool flag = CS$<>8__locals1.ids.Length != 0;
							if (flag)
							{
								int num2;
								int i;
								for (i = 0; i < CS$<>8__locals1.ids.Length; i = num2 + 1)
								{
									IEnumerable<KeyValuePair<string, UserInfo>> _ecb = from item in this.UserOnlineDictionary
									where item.Value.UserId.ToLower() == CS$<>8__locals1.ids[i].ToLower()
									select item;
									bool flag2 = _ecb.Any<KeyValuePair<string, UserInfo>>();
									if (flag2)
									{
										foreach (KeyValuePair<string, UserInfo> item9 in _ecb)
										{
											this.SendMsgToUser(item9.Key, "重启成功" + CS$<>8__locals1.ids[i].ToLower(), "{\"action\":\"reBoot\"}");
										}
									}
									else
									{
										this.SendMsgToUser(CS$<>8__locals1.session.SessionID, "重启失败", "设备离线" + CS$<>8__locals1.ids[i].ToLower());
									}
									num2 = i;
								}
							}
							else
							{
								this.SendMsgToUser(CS$<>8__locals1.session.SessionID, "重启失败", "参数错误");
							}
						}
					}
					else if (num != 399840789U)
					{
						if (num == 835524784U)
						{
							if (text == "setClassId")
							{
								CS$<>8__locals1.ids = CS$<>8__locals1._msgInfo.Info.ToString().Split(new char[]
								{
									'|'
								}, StringSplitOptions.RemoveEmptyEntries);
								bool flag3 = CS$<>8__locals1.ids.Length == 2;
								if (flag3)
								{
									IEnumerable<KeyValuePair<string, UserInfo>> _ecb2 = from item in this.UserOnlineDictionary
									where item.Value.UserId.ToLower() == CS$<>8__locals1.ids[0].ToLower()
									select item;
									bool flag4 = _ecb2.Any<KeyValuePair<string, UserInfo>>();
									if (flag4)
									{
										Guid classId;
										bool flag5 = Guid.TryParse(CS$<>8__locals1.ids[1], out classId);
										if (flag5)
										{
											foreach (KeyValuePair<string, UserInfo> item2 in _ecb2)
											{
												this.SendMsgToUser(item2.Key, "班级ID设定", "{\"action\":\"setClass\",\"info\":\"" + CS$<>8__locals1.ids[1] + "\"}");
											}
										}
										else
										{
											this.SendMsgToUser(CS$<>8__locals1.session.SessionID, "班级ID设定失败", "参数错误");
										}
									}
									else
									{
										this.SendMsgToUser(CS$<>8__locals1.session.SessionID, "班级ID设定失败", "设备离线");
									}
								}
								else
								{
									this.SendMsgToUser(CS$<>8__locals1.session.SessionID, "班级ID设定失败", "参数错误");
								}
							}
						}
					}
					else if (text == "stopScrean")
					{
						bool flag6 = this.ScreanDictionary.ContainsKey(CS$<>8__locals1.session.SessionID);
						if (flag6)
						{
							this.ScreanDictionary.Remove(CS$<>8__locals1.session.SessionID);
						}
						MsgService.log.Error("移除接收截屏设备集合");
					}
				}
				else if (num <= 1036596081U)
				{
					if (num != 889731851U)
					{
						if (num == 1036596081U)
						{
							if (text == "ReBootTime")
							{
								CS$<>8__locals1.ids = CS$<>8__locals1._msgInfo.Info.ToString().Split(new char[]
								{
									'|'
								}, StringSplitOptions.RemoveEmptyEntries);
								bool flag7 = CS$<>8__locals1.ids.Length != 0;
								if (flag7)
								{
									int num2;
									int i;
									for (i = 0; i < CS$<>8__locals1.ids.Length; i = num2 + 1)
									{
										IEnumerable<KeyValuePair<string, UserInfo>> _ecb3 = from item in this.UserOnlineDictionary
										where item.Value.UserId.ToLower() == CS$<>8__locals1.ids[i].ToLower()
										select item;
										bool flag8 = _ecb3.Any<KeyValuePair<string, UserInfo>>();
										if (flag8)
										{
											foreach (KeyValuePair<string, UserInfo> item3 in _ecb3)
											{
												this.SendMsgToUser(item3.Key, "获取开关机成功" + CS$<>8__locals1.ids[i].ToLower(), "{\"action\":\"ReBootTime\"}");
											}
										}
										else
										{
											this.SendMsgToUser(CS$<>8__locals1.session.SessionID, "获取开关机失败", "设备离线" + CS$<>8__locals1.ids[i].ToLower());
										}
										num2 = i;
									}
								}
								else
								{
									this.SendMsgToUser(CS$<>8__locals1.session.SessionID, "获取开关机失败", "参数错误");
								}
							}
						}
					}
					else if (text == "onlineTime")
					{
						decimal OnlineTime = 0m;
						bool flag9 = decimal.TryParse(CS$<>8__locals1._msgInfo.Info.ToString(), out OnlineTime);
						if (flag9)
						{
							Dictionary<string, UserInfo> userOnlineDictionary = this.UserOnlineDictionary;
							lock (userOnlineDictionary)
							{
								bool flag11 = this.UserOnlineDictionary.ContainsKey(CS$<>8__locals1.session.SessionID);
								if (flag11)
								{
									this.bllbrand.SetOnlineTime(this.UserOnlineDictionary[CS$<>8__locals1.session.SessionID].UserId, OnlineTime);
								}
							}
						}
						MsgService.log.Debug("onlineTime:" + OnlineTime.ToString());
					}
				}
				else if (num != 2563086242U)
				{
					if (num == 2617640269U)
					{
						if (text == "setLedOn")
						{
							CS$<>8__locals1.ids = CS$<>8__locals1._msgInfo.Info.ToString().Split(new char[]
							{
								'|'
							}, StringSplitOptions.RemoveEmptyEntries);
							bool flag12 = CS$<>8__locals1.ids.Length != 0;
							if (flag12)
							{
								int num2;
								int i;
								for (i = 0; i < CS$<>8__locals1.ids.Length; i = num2 + 1)
								{
									IEnumerable<KeyValuePair<string, UserInfo>> _ecb4 = from item in this.UserOnlineDictionary
									where item.Value.UserId.ToLower() == CS$<>8__locals1.ids[i].ToLower()
									select item;
									bool flag13 = _ecb4.Any<KeyValuePair<string, UserInfo>>();
									if (flag13)
									{
										foreach (KeyValuePair<string, UserInfo> item4 in _ecb4)
										{
											this.SendMsgToUser(item4.Key, "亮屏成功" + CS$<>8__locals1.ids[i].ToLower(), "{\"action\":\"setLedOn\"}");
										}
									}
									else
									{
										this.SendMsgToUser(CS$<>8__locals1.session.SessionID, "亮屏失败", "设备离线" + CS$<>8__locals1.ids[i].ToLower());
									}
									num2 = i;
								}
							}
							else
							{
								this.SendMsgToUser(CS$<>8__locals1.session.SessionID, "亮屏失败", "参数错误");
							}
						}
					}
				}
				else if (text == "screanRequest")
				{
					bool flag14 = !string.IsNullOrEmpty(CS$<>8__locals1._msgInfo.Info.ToString());
					if (flag14)
					{
						IEnumerable<KeyValuePair<string, UserInfo>> _ecb5 = from item in this.UserOnlineDictionary
						where item.Value.UserId.ToLower() == CS$<>8__locals1._msgInfo.Info.ToString().ToLower()
						select item;
						bool flag15 = _ecb5.Any<KeyValuePair<string, UserInfo>>();
						if (flag15)
						{
							foreach (KeyValuePair<string, UserInfo> item5 in _ecb5)
							{
								bool flag16 = this.ScreanDictionary.ContainsKey(CS$<>8__locals1.session.SessionID);
								if (flag16)
								{
									this.ScreanDictionary.Remove(CS$<>8__locals1.session.SessionID);
								}
								this.ScreanDictionary.Add(CS$<>8__locals1.session.SessionID, item5.Key);
								this.SendMsgToUser(item5.Key, "屏幕请求成功" + CS$<>8__locals1._msgInfo.Info.ToString().ToLower(), "{\"action\":\"screanRequest\"}");
							}
						}
						else
						{
							this.SendMsgToUser(CS$<>8__locals1.session.SessionID, "屏幕请求失败", "设备离线" + CS$<>8__locals1._msgInfo.Info.ToString().ToLower());
						}
					}
					else
					{
						this.SendMsgToUser(CS$<>8__locals1.session.SessionID, "屏幕请求失败", "参数错误");
					}
					MsgService.log.Error("发送屏幕请求:" + CS$<>8__locals1._msgInfo.Info.ToString());
				}
			}
			else if (num <= 3546203337U)
			{
				if (num <= 3298123431U)
				{
					if (num != 2859776681U)
					{
						if (num == 3298123431U)
						{
							if (text == "appSetMode")
							{
								string[] array = CS$<>8__locals1._msgInfo.Info.ToString().Split(new char[]
								{
									'|'
								}, StringSplitOptions.RemoveEmptyEntries);
								for (int k = 0; k < array.Length; k++)
								{
									string seriano = array[k];
									IEnumerable<KeyValuePair<string, UserInfo>> ecb = from item in this.UserOnlineDictionary
									where item.Value.UserId.ToLower() == seriano.ToLower()
									select item;
									bool flag17 = ecb.Any<KeyValuePair<string, UserInfo>>();
									if (flag17)
									{
										Thread.Sleep(50);
										_ecbmode = this.bllbrand.AutoSetMode(seriano.Trim().ToLower());
										foreach (KeyValuePair<string, UserInfo> item6 in ecb)
										{
											Dictionary<string, UserInfo> userOnlineDictionary2 = this.UserOnlineDictionary;
											lock (userOnlineDictionary2)
											{
												item6.Value.ModelType = _ecbmode;
											}
											string key2 = item6.Key;
											string str = "手动模式设定";
											object info = CS$<>8__locals1._msgInfo.Info;
											this.SendMsgToUser(key2, str + ((info != null) ? info.ToString() : null) + "编号:" + seriano.Trim().ToLower(), "{\"action\":\"setMode\",\"info\":\"" + _ecbmode.ToString() + "\",\"reload\":\"1\"}");
										}
									}
								}
							}
						}
					}
					else if (text == "screanRespone")
					{
						int OnlineCount = 0;
						bool flag19 = !string.IsNullOrEmpty(CS$<>8__locals1._msgInfo.Info.ToString());
						if (flag19)
						{
							IEnumerable<KeyValuePair<string, string>> _request = from item in this.ScreanDictionary
							where item.Value == CS$<>8__locals1.session.SessionID
							select item;
							bool flag20 = _request.Any<KeyValuePair<string, string>>();
							if (flag20)
							{
								using (IEnumerator<KeyValuePair<string, string>> enumerator7 = _request.GetEnumerator())
								{
									while (enumerator7.MoveNext())
									{
										KeyValuePair<string, string> item = enumerator7.Current;
										IEnumerable<KeyValuePair<string, UserInfo>> _ecb6 = from online in this.UserOnlineDictionary
										where online.Key == item.Key
										select online;
										bool flag21 = _ecb6.Any<KeyValuePair<string, UserInfo>>();
										if (flag21)
										{
											OnlineCount++;
											this.SendMsgToUser(item.Key, "屏幕请求成功" + CS$<>8__locals1._msgInfo.Info.ToString().ToLower(), "{\"action\":\"screanRespone\",\"info\":\"" + CS$<>8__locals1._msgInfo.Info.ToString() + "\"}");
										}
										else
										{
											bool flag22 = this.ScreanDictionary.ContainsKey(item.Key);
											if (flag22)
											{
												this.ScreanDictionary.Remove(item.Key);
											}
										}
									}
								}
							}
						}
						else
						{
							this.SendMsgToUser(CS$<>8__locals1.session.SessionID, "亮屏失败", "参数错误");
						}
						MsgService.log.Error("发送屏幕请求,设备数:" + OnlineCount.ToString());
						this.SendMsgToUser(CS$<>8__locals1.session.SessionID, "截屏反馈", "{\"action\":\"screanInterval\",\"info\":\"" + ((OnlineCount > 0) ? "1" : "0") + "\"}");
					}
				}
				else if (num != 3360881986U)
				{
					if (num == 3546203337U)
					{
						if (text == "open")
						{
							UserInfo _userInfo = new UserInfo();
							_userInfo = JsonHelper.JsonToObject<UserInfo>(CS$<>8__locals1._msgInfo.Info.ToString());
							bool flag23 = _userInfo.ClientType == "ecb";
							if (flag23)
							{
								bool flag24 = string.IsNullOrEmpty(_userInfo.UserId);
								if (flag24)
								{
									return;
								}
								MsgService.log.Info(string.Format("open操作  来自：{0} SessionID:{1} UserId:{2} ClientId:{3}", new object[]
								{
									_userInfo.ClientType,
									CS$<>8__locals1.session.SessionID,
									_userInfo.UserId,
									_userInfo.ClientId
								}));
								_userInfo.ModelType = this.bllbrand.AutoSetMode(_userInfo.UserId);
								this.bllbrand.SetOnline(_userInfo.UserId, true);
							}
							List<string> lstKey = new List<string>();
							Dictionary<string, UserInfo> userOnlineDictionary3 = this.UserOnlineDictionary;
							lock (userOnlineDictionary3)
							{
								IEnumerable<KeyValuePair<string, UserInfo>> _usersOnline = from item in this.UserOnlineDictionary
								where item.Value.UserId.ToLower() == _userInfo.UserId.ToLower()
								select item;
								foreach (KeyValuePair<string, UserInfo> _user in _usersOnline)
								{
									bool flag26 = _user.Value.ClientId != _userInfo.ClientId && _user.Value.ClientType.ToLower() != "pc" && _userInfo.ClientType.ToLower() != "pc";
									if (flag26)
									{
										this.SendMsgToUser(_user.Key, _user.Value.Cname, "logout");
										MsgService.log.Info(string.Format("logout操作  来自：{0} ClientId:{1}", _userInfo.UserId, _user.Value.ClientId));
										lstKey.Add(_user.Key);
									}
								}
							}
							foreach (string key in lstKey)
							{
								Dictionary<string, UserInfo> userOnlineDictionary4 = this.UserOnlineDictionary;
								lock (userOnlineDictionary4)
								{
									this.UserOnlineDictionary.Remove(key);
								}
							}
							Dictionary<string, UserInfo> userOnlineDictionary5 = this.UserOnlineDictionary;
							lock (userOnlineDictionary5)
							{
								bool flag29 = !this.UserOnlineDictionary.ContainsKey(CS$<>8__locals1.session.SessionID);
								if (flag29)
								{
									this.UserOnlineDictionary.Add(CS$<>8__locals1.session.SessionID, _userInfo);
								}
								else
								{
									this.UserOnlineDictionary[CS$<>8__locals1.session.SessionID] = _userInfo;
								}
							}
							Dictionary<string, UserInfo> userDictionary = this.UserDictionary;
							lock (userDictionary)
							{
								string _UserId = _userInfo.UserId.ToLower();
								bool flag31 = !this.UserDictionary.ContainsKey(_UserId);
								if (flag31)
								{
									this.UserDictionary.Add(_UserId, _userInfo);
								}
								else
								{
									this.UserDictionary[_UserId] = _userInfo;
								}
							}
						}
					}
				}
				else if (text == "attendance")
				{
					CS$<>8__locals1.ids = CS$<>8__locals1._msgInfo.Info.ToString().Split(new char[]
					{
						'|'
					}, StringSplitOptions.RemoveEmptyEntries);
					Guid PlaceId;
					bool flag32 = CS$<>8__locals1.ids.Length == 2 && Guid.TryParse(CS$<>8__locals1.ids[0], out PlaceId) && !string.IsNullOrEmpty(CS$<>8__locals1.ids[1]);
					if (flag32)
					{
						try
						{
							ECB.API.Model.ecb_iccard_bind modelCard = this.bllCard.GetModel(CS$<>8__locals1.ids[1]);
							bool flag33 = modelCard != null;
							if (flag33)
							{
								ECB.API.Model.ecb_MoveRecord modelMove = new ECB.API.Model.ecb_MoveRecord();
								modelMove.UserId = modelCard.UserId;
								modelMove.PlaceId = PlaceId;
								modelMove.ClassId = PlaceId;
								modelMove.ColumnId = modelCard.ColumnId;
								this.bllMove.Add(modelMove);
								DataTable dtMsg = this.bllkqStu.StudentSubmitAttendance(modelCard.ColumnId, modelCard.UserId, PlaceId, "").Tables[0];
								ILog log = MsgService.log;
								string[] array2 = new string[7];
								array2[0] = "attendance";
								int num3 = 1;
								int num2 = this.Count;
								this.Count = num2 + 1;
								array2[num3] = num2.ToString();
								array2[2] = ":卡号";
								array2[3] = CS$<>8__locals1.ids[1];
								array2[4] = "结果:";
								array2[5] = dtMsg.Rows[0]["code"].ToString();
								array2[6] = dtMsg.Rows[0]["msg"].ToString();
								log.Error(string.Concat(array2));
								bool flag34 = !string.IsNullOrEmpty(dtMsg.Rows[0]["code"].ToString()) && dtMsg.Rows[0]["code"].ToString() != "0";
								if (flag34)
								{
									this.SendMsgToUser(CS$<>8__locals1.session.SessionID, "考勤", string.Concat(new string[]
									{
										"{\"action\":\"msg\",\"info\":\"",
										dtMsg.Rows[0]["msg"].ToString(),
										"\",\"code\":\"",
										dtMsg.Rows[0]["code"].ToString(),
										"\",\"userId\":\"",
										modelCard.UserId.ToString(),
										"\"}"
									}));
								}
							}
						}
						catch (Exception ex)
						{
							MsgService.log.Error("attendance:" + ex.ToString());
						}
					}
				}
			}
			else if (num <= 3661986171U)
			{
				if (num != 3630609449U)
				{
					if (num == 3661986171U)
					{
						if (text == "syncFaceData")
						{
							int ColumnID;
							bool flag35 = int.TryParse(CS$<>8__locals1._msgInfo.Info.ToString(), out ColumnID);
							if (flag35)
							{
								ECB.API.BLL.ecb_classbrands bllEcb = new ECB.API.BLL.ecb_classbrands();
								ECB.API.BLL.face_lib bllFace = new ECB.API.BLL.face_lib();
								int nCount = 0;
								DataTable dtFace = bllFace.GetList("[timestamp],[PicPath],[UserId]", "[face_lib]", "[ColumnId]=" + ColumnID.ToString(), "[timestamp]").Tables[0];
								DataTable dtEcb = bllEcb.GetList("IsOnline=1 and BrandsType in(1,2) and ColumnId=" + ColumnID.ToString()).Tables[0];
								bool flag36 = dtFace.Rows.Count > 0;
								if (flag36)
								{
									string resualt = "{\"action\":\"SyncFaceData\",\"info\":" + JsonConvert.SerializeObject(dtFace) + "}";
									MsgService.log.Error("人脸库:" + resualt);
									using (IEnumerator enumerator10 = dtEcb.Rows.GetEnumerator())
									{
										while (enumerator10.MoveNext())
										{
											DataRow drEcb = (DataRow)enumerator10.Current;
											IEnumerable<KeyValuePair<string, UserInfo>> _ecb7 = from item in this.UserOnlineDictionary
											where item.Value.UserId.ToLower() == drEcb["SeriaNo"].ToString().ToLower()
											select item;
											bool flag37 = _ecb7.Any<KeyValuePair<string, UserInfo>>();
											if (flag37)
											{
												foreach (KeyValuePair<string, UserInfo> item7 in _ecb7)
												{
													this.SendMsgToUser(item7.Key, "同步人脸:" + drEcb["SeriaNo"].ToString(), resualt);
													nCount++;
												}
											}
										}
									}
								}
								this.SendMsgToUser(CS$<>8__locals1.session.SessionID, "同步人脸", "成功同步" + nCount.ToString() + "块班牌!");
							}
							else
							{
								this.SendMsgToUser(CS$<>8__locals1.session.SessionID, "同步人脸", "参数错误");
							}
						}
					}
				}
				else if (text == "setLedOff")
				{
					CS$<>8__locals1.ids = CS$<>8__locals1._msgInfo.Info.ToString().Split(new char[]
					{
						'|'
					}, StringSplitOptions.RemoveEmptyEntries);
					bool flag38 = CS$<>8__locals1.ids.Length != 0;
					if (flag38)
					{
						int num2;
						int i;
						for (i = 0; i < CS$<>8__locals1.ids.Length; i = num2 + 1)
						{
							IEnumerable<KeyValuePair<string, UserInfo>> _ecb8 = from item in this.UserOnlineDictionary
							where item.Value.UserId.ToLower() == CS$<>8__locals1.ids[i].ToLower()
							select item;
							bool flag39 = _ecb8.Any<KeyValuePair<string, UserInfo>>();
							if (flag39)
							{
								foreach (KeyValuePair<string, UserInfo> item8 in _ecb8)
								{
									this.SendMsgToUser(item8.Key, "息屏成功:" + CS$<>8__locals1.ids[i].ToLower(), "{\"action\":\"setLedOff\"}");
								}
							}
							else
							{
								this.SendMsgToUser(CS$<>8__locals1.session.SessionID, "息屏失败", "设备离线:" + CS$<>8__locals1.ids[i].ToLower());
							}
							num2 = i;
						}
					}
					else
					{
						this.SendMsgToUser(CS$<>8__locals1.session.SessionID, "息屏失败", "参数错误");
					}
				}
			}
			else if (num != 3960861557U)
			{
				if (num == 4278471480U)
				{
					if (text == "getModeList")
					{
						CS$<>8__locals1.ids = CS$<>8__locals1._msgInfo.Info.ToString().Split(new char[]
						{
							'|'
						}, StringSplitOptions.RemoveEmptyEntries);
						Dictionary<string, string> EcbInfoDictionary = new Dictionary<string, string>();
						Dictionary<string, UserInfo> userOnlineDictionary6 = this.UserOnlineDictionary;
						lock (userOnlineDictionary6)
						{
							string[] ids = CS$<>8__locals1.ids;
							for (int j = 0; j < ids.Length; j++)
							{
								string SeriaNo = ids[j];
								IEnumerable<KeyValuePair<string, UserInfo>> temp = from item in this.UserOnlineDictionary
								where item.Value.UserId.ToLower() == SeriaNo.ToLower()
								select item;
								bool flag41 = temp.Any<KeyValuePair<string, UserInfo>>();
								if (flag41)
								{
									bool flag42 = !EcbInfoDictionary.ContainsKey(SeriaNo);
									if (flag42)
									{
										bool flag43 = temp.First<KeyValuePair<string, UserInfo>>().Value.ModelType.ToString() == "";
										if (flag43)
										{
											EcbInfoDictionary.Add(SeriaNo, "暂无信息");
										}
										else
										{
											EcbInfoDictionary.Add(SeriaNo, CommonEnums.Getecb_StatusCode(temp.First<KeyValuePair<string, UserInfo>>().Value.ModelType.ToString()));
										}
									}
								}
								else
								{
									bool flag44 = !EcbInfoDictionary.ContainsKey(SeriaNo);
									if (flag44)
									{
										EcbInfoDictionary.Add(SeriaNo, CommonEnums.Getecb_StatusCode(-1.ToString()));
									}
								}
							}
						}
						this.SendMsgToUser(CS$<>8__locals1.session.SessionID, "获取模式列表", JsonConvert.SerializeObject(EcbInfoDictionary));
					}
				}
			}
			else if (text == "autoSetMode")
			{
				_ecbmode = this.bllbrand.AutoSetMode(CS$<>8__locals1._msgInfo.Info.ToString());
				Dictionary<string, UserInfo> userOnlineDictionary7 = this.UserOnlineDictionary;
				lock (userOnlineDictionary7)
				{
					bool flag46 = this.UserOnlineDictionary.ContainsKey(CS$<>8__locals1.session.SessionID);
					if (flag46)
					{
						this.UserOnlineDictionary[CS$<>8__locals1.session.SessionID].ModelType = _ecbmode;
					}
				}
				this.SendMsgToUser(CS$<>8__locals1.session.SessionID, value + "---模式设定:" + _ecbmode.ToString(), "{\"action\":\"setMode\",\"info\":\"" + _ecbmode.ToString() + "\"}");
			}
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00004978 File Offset: 0x00002B78
		private void ws_SessionClosed(WebSocketSession session, CloseReason value)
		{
			string userId = string.Empty;
			string ClientType = string.Empty;
			Dictionary<string, UserInfo> userOnlineDictionary = this.UserOnlineDictionary;
			lock (userOnlineDictionary)
			{
				bool flag2 = this.UserOnlineDictionary.ContainsKey(session.SessionID);
				if (flag2)
				{
					UserInfo userinfo = this.UserOnlineDictionary[session.SessionID];
					userId = userinfo.UserId;
					MsgService.log.Info(string.Format("会话关闭{2}，关闭原因：{0}  来自：{1}  类型:{3}", new object[]
					{
						value,
						session.RemoteEndPoint,
						string.IsNullOrEmpty(userId) ? userinfo.ClientId : userId,
						userinfo.ClientType
					}));
					bool flag3 = userinfo.ClientType == "ecb";
					if (flag3)
					{
						this.bllbrand.SetOnline(userId, false);
					}
					Dictionary<string, UserInfo> userDictionary = this.UserDictionary;
					lock (userDictionary)
					{
						bool flag5 = this.UserDictionary.ContainsKey(userId);
						if (flag5)
						{
							this.UserDictionary[userId].ClientId = "";
						}
					}
				}
				this.UserOnlineDictionary.Remove(session.SessionID);
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00004AF4 File Offset: 0x00002CF4
		private void TimerMsgEvent(object sender, ElapsedEventArgs e)
		{
			this._timerMsg.Stop();
			bool flag = DateTime.Now.Hour > 7 && DateTime.Now.Hour < 23;
			if (flag)
			{
				DataSet ds = this.bll_msg_receive.GetMsgReceive();
				bool flag2 = ds != null && ds.Tables[0].Rows.Count > 0;
				if (flag2)
				{
					string _id = "";
					string _title = "";
					string _content = "";
					string _url = "";
					bool _flag = false;
					DataRowCollection drc = ds.Tables[0].Rows;
					foreach (object obj in drc)
					{
						DataRow dr = (DataRow)obj;
						try
						{
							_id = dr["id"].ToString();
							string _cateId = dr["RootCate"].ToString();
							_title = dr["msg_title"].ToString();
							bool flag3 = _cateId.Equals("16");
							if (flag3)
							{
								_flag = this.SendQyWechatMessage(dr["msg_content"].ToString());
							}
							else
							{
								bool flag4 = !this.UserDictionary.ContainsKey(dr["userId"].ToString().ToLower());
								if (flag4)
								{
									try
									{
										ECB.API.Model.xy_app_msg_receive model_msg_receive = new ECB.API.Model.xy_app_msg_receive();
										model_msg_receive = this.bll_msg_receive.GetModel(Guid.Parse(_id));
										bool flag5 = model_msg_receive != null;
										if (flag5)
										{
											model_msg_receive.gt_result = "-2";
											model_msg_receive.gt_status = "-2";
											model_msg_receive.push_time = new DateTime?(DateTime.Now);
											this.bll_msg_receive.Update(model_msg_receive);
											MsgService.log.Debug("id=" + _id + "推送人不存在ClientId111");
										}
									}
									catch (Exception ex)
									{
										MsgService.log.Error("id=" + _id + "更新ClientId不存在结果失败" + ex.Message.Replace("\r\n", ""));
									}
									continue;
								}
								UserInfo _users = this.UserDictionary[dr["userId"].ToString().ToLower()];
								bool flag6 = _users.UserId.ToLower() == dr["userId"].ToString().ToLower() && !string.IsNullOrWhiteSpace(_users.ClientId) && _users.ClientId != "null";
								if (flag6)
								{
									_flag = false;
									ContentInfo _contentInfo = new ContentInfo();
									_contentInfo = JsonHelper.JsonToObject<ContentInfo>(dr["msg_content"].ToString());
									_content = _contentInfo.content;
									_url = _contentInfo.url;
									string ClientId = _users.ClientId;
									string TransmissionContent = string.Format("{{\"title\":\"{0}\",\"content\":\"{1}\",\"payload\":{{\"id\":\"{3}\",\"cateId\":\"{4}\",\"url\":\"{2}\"}}}}", new object[]
									{
										_title,
										_content,
										_url,
										_id,
										_cateId
									});
									TransmissionTemplate template = template.TransmissionTemplate(TransmissionContent, "", "", "2");
									string str_return = new PushMessage().PushMessageToSingle(template, ClientId);
									MsgService.log.Debug(string.Format("个推推送：{0} ，结果：{1}  内容:{2}", _users.Cname + ClientId, str_return, TransmissionContent));
									bool flag7 = str_return.Contains("\"result\":\"ok\"");
									if (flag7)
									{
										_flag = true;
										try
										{
											GetuiResult _gtResult = new GetuiResult();
											_gtResult = JsonHelper.JsonToObject<GetuiResult>(str_return);
											ECB.API.Model.xy_app_msg_receive model_msg_receive2 = new ECB.API.Model.xy_app_msg_receive();
											model_msg_receive2 = this.bll_msg_receive.GetModel(Guid.Parse(_id));
											bool flag8 = model_msg_receive2 != null;
											if (flag8)
											{
												model_msg_receive2.gt_result = _gtResult.result;
												model_msg_receive2.gt_status = _gtResult.status;
												model_msg_receive2.gt_taskId = _gtResult.taskId;
												this.bll_msg_receive.Update(model_msg_receive2);
											}
										}
										catch (Exception ex2)
										{
											MsgService.log.Error("更新个推结果失败，id=" + _id + "，错误内容：" + ex2.Message.Replace("\r\n", ""));
										}
									}
									XingeApp xgApp = new XingeApp(this.xgAPPID, this.xgAccessID, this.xgSecretKey);
									Message message = new Message();
									message.setType("notify");
									message.setTitle(_title);
									message.setContent(_content);
									int n_id = new Random().Next(1, 99999);
									Style _style = new Style(3, 1, 1, 1, n_id);
									_style.setRing(1);
									message.setStyle(_style);
									ClickAction xgClickAction = new ClickAction();
									xgClickAction.setIntent(string.Format("xgscheme://com.xg.push/notify_detail?url={0}&title={1}&msgReceiveId={2}", _url, _title, _id));
									xgClickAction.setActionType(3);
									message.setAction(xgClickAction);
									str_return = xgApp.PushSingleDevice(ClientId, message);
									MsgService.log.Debug(string.Format("信鸽推送：{0} ，结果：{1}  ", _users.Cname, str_return));
									bool flag9 = str_return.Contains("\"ret_code\":0");
									if (flag9)
									{
										_flag = true;
										try
										{
											XingeResult _xgResult = new XingeResult();
											_xgResult = JsonHelper.JsonToObject<XingeResult>(str_return);
											ECB.API.Model.xy_app_msg_receive model_msg_receive3 = new ECB.API.Model.xy_app_msg_receive();
											model_msg_receive3 = this.bll_msg_receive.GetModel(Guid.Parse(_id));
											bool flag10 = model_msg_receive3 != null;
											if (flag10)
											{
												model_msg_receive3.gt_result = _xgResult.result;
												model_msg_receive3.gt_status = _xgResult.ret_code;
												model_msg_receive3.gt_taskId = _xgResult.push_id;
												this.bll_msg_receive.Update(model_msg_receive3);
											}
										}
										catch (Exception ex3)
										{
											MsgService.log.Error("更新信鸽结果失败，id=" + _id + "，错误内容：" + ex3.Message.Replace("\r\n", ""));
										}
									}
								}
								bool flag11 = string.IsNullOrWhiteSpace(_users.ClientId) || _users.ClientId == "null";
								if (flag11)
								{
									try
									{
										ECB.API.Model.xy_app_msg_receive model_msg_receive4 = new ECB.API.Model.xy_app_msg_receive();
										model_msg_receive4 = this.bll_msg_receive.GetModel(Guid.Parse(_id));
										bool flag12 = model_msg_receive4 != null;
										if (flag12)
										{
											model_msg_receive4.gt_result = "-1";
											model_msg_receive4.gt_status = "-1";
											model_msg_receive4.push_time = new DateTime?(DateTime.Now);
											this.bll_msg_receive.Update(model_msg_receive4);
											MsgService.log.Debug("id=" + _id + "推送人不存在ClientId");
										}
									}
									catch (Exception ex4)
									{
										MsgService.log.Error("id=" + _id + "更新ClientId不存在结果失败" + ex4.Message.Replace("\r\n", ""));
									}
								}
							}
							bool flag13 = _flag;
							if (flag13)
							{
								try
								{
									this.bll_msg_receive.UpdatePushTime((Guid)dr["id"]);
								}
								catch (Exception ex5)
								{
									MsgService.log.Error("更新消息的推送时间失败，id=" + _id + "，错误内容：" + ex5.Message.Replace("\r\n", ""));
								}
							}
						}
						catch (Exception ex6)
						{
							MsgService.log.Error(string.Concat(new string[]
							{
								"消息推送过程发生错误，id=",
								_id,
								"，错误内容：",
								ex6.Message.Replace("\r\n", ""),
								ex6.StackTrace
							}));
						}
					}
				}
			}
			this._timerMsg.Start();
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00005344 File Offset: 0x00003544
		private bool SendQyWechatMessage(string content)
		{
			JObject jObject = JsonConvert.DeserializeObject<JObject>(content);
			string wxConfig = jObject["WXConfigId"].ToString();
			string message = jObject["WXMessage"].ToString();
			QySendMessageApi sendMessageApi = new QySendMessageApi(wxConfig);
			QySendMessageResult messageResult = sendMessageApi.SendMessage(message);
			return messageResult.errcode == ReturnCode_QY.请求成功;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000053A8 File Offset: 0x000035A8
		private void TimerSystemEvent(object sender, ElapsedEventArgs e)
		{
			string storedProcName = "up_msg";
			IDataParameter[] parameters = new SqlParameter[0];
			DbHelperSQL.RunProcedure(storedProcName, parameters, null);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000053CC File Offset: 0x000035CC
		private void TimerPlanEvent(object sender, ElapsedEventArgs e)
		{
			bool flag = DateTime.Now.ToString("HH:mm") == "08:00";
			if (flag)
			{
				string _whereDutyData = string.Format(" convert(nvarchar(10),CreateTime,120)=convert(nvarchar(10),'{0}',120) \r\n            and ItemScore<>-1", DateTime.Now.AddDays(-1.0).ToString("yyyy-MM-dd"));
				DataTable dtDutyGrade = this.bllRecord.GetPushGrade(_whereDutyData).Tables[0];
				foreach (object obj in dtDutyGrade.Rows)
				{
					DataRow drGrade = (DataRow)obj;
					List<string> UserIds = new List<string>();
					_whereDutyData = string.Format(" convert(nvarchar(10),CreateTime,120)=convert(nvarchar(10),'{0}',120) \r\n            and ItemScore<>-1 and GradeId='{1}'", DateTime.Now.AddDays(-1.0).ToString("yyyy-MM-dd"), drGrade["ID"]);
					DataTable dtDutyClass = this.bllRecord.GetPushClass(_whereDutyData).Tables[0];
					foreach (object obj2 in dtDutyClass.Rows)
					{
						DataRow drClass = (DataRow)obj2;
						bool flag2 = !string.IsNullOrEmpty(drClass["UserID"].ToString());
						if (flag2)
						{
							UserIds.Add(drClass["UserID"].ToString());
						}
					}
					ECB.API.Model.xy_app_msg model_msg = new ECB.API.Model.xy_app_msg();
					string _content = "{\"content\":\"" + DateTime.Now.AddDays(-1.0).ToString("yyyy 年 M 月 d 日") + "班级评比结果来了，请查看\",\"url\":\"/htmls/app-list/guest-book.html\",\"pcUrl\":\"\"}";
					model_msg.businessId = "";
					model_msg.cateId = "08";
					model_msg.catePath = "08";
					model_msg.msg_content = _content;
					model_msg.msg_title = "班级评比";
					model_msg.msg_type = new int?(1);
					model_msg.receive_type = new int?(3);
					model_msg.send_time = new DateTime?(DateTime.Now);
					model_msg.id = Guid.NewGuid();
					bool flag3 = UserIds.Count > 0;
					if (flag3)
					{
						model_msg.receive_num = new int?(UserIds.Count);
						new ECB.API.BLL.xy_app_msg().SendMsgToPrents(model_msg, UserIds, "/htmls/app-list/guest-book.html", "");
					}
				}
			}
			bool flag4 = DateTime.Now.ToString("HH:mm") == "08:00" && Convert.ToInt32(DateTime.Now.DayOfWeek) == 1;
			if (flag4)
			{
			}
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000056CC File Offset: 0x000038CC
		private bool SendMsgToUser(string sessionId, string cname, string msg)
		{
			bool flag = this.ws != null;
			if (flag)
			{
				WebSocketSession session = this.ws.GetSessionByID(sessionId);
				bool flag2 = session != null;
				if (flag2)
				{
					session.Send(msg);
					bool flag3 = msg.Length < 2000;
					if (flag3)
					{
						MsgService.log.Debug(string.Format("webSocket服务端发送消息到 {0} ：{1}", cname, msg));
					}
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00005740 File Offset: 0x00003940
		private void SendMsgToAll(string msg)
		{
			foreach (WebSocketSession session in this.ws.GetAllSessions())
			{
				bool flag = session != null;
				if (flag)
				{
					session.Send(msg);
				}
			}
			MsgService.log.Debug(string.Format("发送全体消息：{0}    ", msg));
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000057B8 File Offset: 0x000039B8
		private void ApiSocketStart()
		{
			string _apiSorketUrl = ConfigHelper.GetConfigString("ApiSorketUrl");
			MsgService.log.Error(DateTime.Now.ToString() + "|服务器:准备建立WebSock连接" + _apiSorketUrl);
			new Fleck.WebSocketServer(_apiSorketUrl)
			{
				RestartAfterListenError = true
			}.Start(delegate(IWebSocketConnection socket)
			{
				socket.OnOpen = delegate()
				{
					string clientUrl = socket.ConnectionInfo.ClientIpAddress + ":" + socket.ConnectionInfo.ClientPort.ToString();
					MsgService.dic_Sockets.Add(clientUrl, socket);
					MsgService.log.Error(DateTime.Now.ToString() + "|服务器:" + clientUrl + " 建立WebSock连接");
				};
				socket.OnClose = delegate()
				{
					string clientUrl = socket.ConnectionInfo.ClientIpAddress + ":" + socket.ConnectionInfo.ClientPort.ToString();
					bool flag = MsgService.dic_Sockets.ContainsKey(clientUrl);
					if (flag)
					{
						MsgService.dic_Sockets.Remove(clientUrl);
					}
					MsgService.log.Error(DateTime.Now.ToString() + "|服务器:" + clientUrl + " 断开WebSock连接");
				};
				socket.OnMessage = delegate(string message)
				{
					bool flag = message.Length < 20;
					if (!flag)
					{
						MsgService.log.Error(string.Format("收到数据:{0}", message));
						string clientUrl = socket.ConnectionInfo.ClientIpAddress + ":" + socket.ConnectionInfo.ClientPort.ToString();
						ApiMsg _msgInfo = new ApiMsg();
						try
						{
							_msgInfo = JsonConvert.DeserializeObject<ApiMsg>(message);
							ApiRecord Data = _msgInfo.Data[0].Record;
							ECB.API.Model.api_kq_inout modelInOut = new ECB.API.Model.api_kq_inout();
							bool flag2 = !string.IsNullOrEmpty(Data.Cardid);
							if (flag2)
							{
								ECB.API.Model.aspnet_Membership modelMembership = this.bllMembership.GetModelByICCardNo(Data.Cardid);
								bool flag3 = modelMembership != null;
								if (flag3)
								{
									modelInOut.Name = modelMembership.CName;
									modelInOut.IdCardNo = modelMembership.IDCardNo;
									modelInOut.ColumnId = new int?(modelMembership.ColumnID);
									modelInOut.UserId = modelMembership.UserId;
									modelInOut.ColumnPath = modelMembership.ColumnPath;
									ECB.API.Model.JC_ClassInfos modelClass = this.bllClass.GetClassByStudentId(modelMembership.UserId);
									bool flag4 = modelClass != null;
									if (flag4)
									{
										int AttendStage = 0;
										modelInOut.ClassId = modelClass.ID;
										modelInOut.ClassName = modelClass.ClassName;
										modelInOut.GradeId = modelClass.GradeId;
										modelInOut.TeacherNo = modelClass.TeacherNo;
										modelInOut.AttendanceStatus = this.bllInOut.GetAttendanceStatus(modelClass.GradeId, Data.ReadTime, Data.Flag.ToString(), out AttendStage);
										modelInOut.AttendStage = AttendStage;
									}
								}
							}
							modelInOut.Id = Guid.NewGuid();
							modelInOut.CardNo = Data.Cardid;
							modelInOut.AttendanceType = Data.Flag.ToString();
							modelInOut.DeviceNo = Data.Deviceid;
							modelInOut.Place = "";
							modelInOut.ReadDateTime = new DateTime?(Data.ReadTime);
							modelInOut.SendDateTime = null;
							modelInOut.PlaceType = null;
							modelInOut.IsPush = new int?(0);
							modelInOut.Company = "rfid";
							this.bllInOut.Add(modelInOut);
						}
						catch (Exception)
						{
							MsgService.log.Error(string.Format("收到数据异常  来自： SessionID:{1} 数据:{0}", message, clientUrl));
						}
					}
				};
				socket.OnError = delegate(Exception ex)
				{
					MsgService.log.Error(DateTime.Now.ToString() + "|服务器:出现错误:" + ex.ToString());
				};
			});
			System.Timers.Timer _timerSystem = new System.Timers.Timer();
			_timerSystem.Interval = 30000.0;
			_timerSystem.Elapsed += MsgService.Live;
			_timerSystem.Enabled = true;
			_timerSystem.AutoReset = true;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00005850 File Offset: 0x00003A50
		public static void Live(object sender, ElapsedEventArgs e)
		{
			foreach (IWebSocketConnection item in MsgService.dic_Sockets.Values)
			{
				item.Send("live");
			}
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000058AC File Offset: 0x00003AAC
		public static DateTime GetDateTimeFrom1970Ticks(long curSeconds)
		{
			return TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1)).AddSeconds((double)curSeconds);
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000058E0 File Offset: 0x00003AE0
		protected override void Dispose(bool disposing)
		{
			bool flag = disposing && this.components != null;
			if (flag)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00005917 File Offset: 0x00003B17
		private void InitializeComponent()
		{
			base.ServiceName = "Service1";
		}

		// Token: 0x04000001 RID: 1
		private static ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

		// Token: 0x04000002 RID: 2
		private ECB.API.BLL.aspnet_Membership bllMembership = new ECB.API.BLL.aspnet_Membership();

		// Token: 0x04000003 RID: 3
		private ECB.API.BLL.api_kq_inout bllInOut = new ECB.API.BLL.api_kq_inout();

		// Token: 0x04000004 RID: 4
		private ECB.API.BLL.JC_ClassInfos bllClass = new ECB.API.BLL.JC_ClassInfos();

		// Token: 0x04000005 RID: 5
		private ECB.API.BLL.xy_app_msg_receive bll_msg_receive = new ECB.API.BLL.xy_app_msg_receive();

		// Token: 0x04000006 RID: 6
		private readonly Dictionary<string, UserInfo> UserOnlineDictionary = new Dictionary<string, UserInfo>();

		// Token: 0x04000007 RID: 7
		private static IDictionary<string, IWebSocketConnection> dic_Sockets = new Dictionary<string, IWebSocketConnection>();

		// Token: 0x04000008 RID: 8
		private readonly Dictionary<string, UserInfo> UserDictionary = new Dictionary<string, UserInfo>();

		// Token: 0x04000009 RID: 9
		private ECB.API.BLL.ecb_classbrands bllbrand = new ECB.API.BLL.ecb_classbrands();

		// Token: 0x0400000A RID: 10
		private ECB.API.BLL.JC_TimetableConfig blltimeconfig = new ECB.API.BLL.JC_TimetableConfig();

		// Token: 0x0400000B RID: 11
		private ECB.API.BLL.ecb_TimeTable blltimetable = new ECB.API.BLL.ecb_TimeTable();

		// Token: 0x0400000C RID: 12
		private ECB.API.BLL.nxwrz_records bllRecord = new ECB.API.BLL.nxwrz_records();

		// Token: 0x0400000D RID: 13
		private ECB.API.BLL.ecb_iccard_bind bllCard = new ECB.API.BLL.ecb_iccard_bind();

		// Token: 0x0400000E RID: 14
		private ECB.API.BLL.ecb_MoveRecord bllMove = new ECB.API.BLL.ecb_MoveRecord();

		// Token: 0x0400000F RID: 15
		private ECB.API.BLL.ecb_kq_class_student bllkqStu = new ECB.API.BLL.ecb_kq_class_student();

		// Token: 0x04000010 RID: 16
		private ECB.API.BLL.ecb_place bllPlace = new ECB.API.BLL.ecb_place();

		// Token: 0x04000011 RID: 17
		private ECB.API.BLL.ecb_WGRecord bllWGRecord = new ECB.API.BLL.ecb_WGRecord();

		// Token: 0x04000012 RID: 18
		private SuperSocket.WebSocket.WebSocketServer ws;

		// Token: 0x04000013 RID: 19
		private readonly Dictionary<string, string> WGDictionary = new Dictionary<string, string>();

		// Token: 0x04000014 RID: 20
		private readonly Dictionary<string, string> ScreanDictionary = new Dictionary<string, string>();

		// Token: 0x04000015 RID: 21
		private System.Timers.Timer _timerMsg = new System.Timers.Timer();

		// Token: 0x04000016 RID: 22
		private string xgAPPID = "1749757b57042";

		// Token: 0x04000017 RID: 23
		private long xgAccessID = 2100338668L;

		// Token: 0x04000018 RID: 24
		private string xgSecretKey = "47f2175bd3eb92351d6a4d33df07b26b";

		// Token: 0x04000019 RID: 25
		private int Count = 0;

		// Token: 0x0400001A RID: 26
		private IContainer components = null;
	}
}
