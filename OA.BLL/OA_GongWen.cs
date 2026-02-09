using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000038 RID: 56
	public class OA_GongWen
	{
		// Token: 0x060002E7 RID: 743 RVA: 0x0003314C File Offset: 0x0003134C
		public bool Exists(int GongWenID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_GongWen");
			stringBuilder.Append(" where GongWenID=@GongWenID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GongWenID", SqlDbType.Int, 4)
			};
			array[0].Value = GongWenID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x000331AC File Offset: 0x000313AC
		public int Add(OA_GongWen model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_GongWen(");
			stringBuilder.Append("GongWenTitle,GongWenNO,GongWenDept,GongWenContent,Views,IsGlobal,LiuChengID,ReceiveUsers,SendUserID,SendTime,UpdateTime,CanForward,IsReceipt,GongWenStatus,NowNode,AreaId,AreaPath,IsOver)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@GongWenTitle,@GongWenNO,@GongWenDept,@GongWenContent,@Views,@IsGlobal,@LiuChengID,@ReceiveUsers,@SendUserID,@SendTime,@UpdateTime,@CanForward,@IsReceipt,@GongWenStatus,@NowNode,@AreaId,@AreaPath,@IsOver)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GongWenTitle", SqlDbType.NVarChar, 50),
				new SqlParameter("@GongWenNO", SqlDbType.NVarChar, 50),
				new SqlParameter("@GongWenDept", SqlDbType.NVarChar, 50),
				new SqlParameter("@GongWenContent", SqlDbType.NText),
				new SqlParameter("@Views", SqlDbType.Int, 4),
				new SqlParameter("@IsGlobal", SqlDbType.Bit, 1),
				new SqlParameter("@LiuChengID", SqlDbType.Int, 4),
				new SqlParameter("@ReceiveUsers", SqlDbType.VarChar, -1),
				new SqlParameter("@SendUserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SendTime", SqlDbType.DateTime),
				new SqlParameter("@UpdateTime", SqlDbType.DateTime),
				new SqlParameter("@CanForward", SqlDbType.Bit, 1),
				new SqlParameter("@IsReceipt", SqlDbType.Bit, 1),
				new SqlParameter("@GongWenStatus", SqlDbType.Int, 4),
				new SqlParameter("@NowNode", SqlDbType.Int, 4),
				new SqlParameter("@AreaId", SqlDbType.Int, 4),
				new SqlParameter("@AreaPath", SqlDbType.VarChar, 50),
				new SqlParameter("@IsOver", SqlDbType.Bit, 1)
			};
			array[0].Value = model.GongWenTitle;
			array[1].Value = model.GongWenNO;
			array[2].Value = model.GongWenDept;
			array[3].Value = model.GongWenContent;
			array[4].Value = model.Views;
			array[5].Value = model.IsGlobal;
			array[6].Value = model.LiuChengID;
			array[7].Value = model.ReceiveUsers;
			array[8].Value = model.SendUserID;
			array[9].Value = model.SendTime;
			array[10].Value = model.UpdateTime;
			array[11].Value = model.CanForward;
			array[12].Value = model.IsReceipt;
			array[13].Value = model.GongWenStatus;
			array[14].Value = model.NowNode;
			array[15].Value = model.AreaId;
			array[16].Value = model.AreaPath;
			array[17].Value = model.IsOver;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x00033480 File Offset: 0x00031680
		public bool Update(OA_GongWen model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_GongWen set ");
			stringBuilder.Append("GongWenTitle=@GongWenTitle,");
			stringBuilder.Append("GongWenNO=@GongWenNO,");
			stringBuilder.Append("GongWenDept=@GongWenDept,");
			stringBuilder.Append("GongWenContent=@GongWenContent,");
			stringBuilder.Append("Views=@Views,");
			stringBuilder.Append("IsGlobal=@IsGlobal,");
			stringBuilder.Append("LiuChengID=@LiuChengID,");
			stringBuilder.Append("ReceiveUsers=@ReceiveUsers,");
			stringBuilder.Append("SendUserID=@SendUserID,");
			stringBuilder.Append("SendTime=@SendTime,");
			stringBuilder.Append("UpdateTime=@UpdateTime,");
			stringBuilder.Append("CanForward=@CanForward,");
			stringBuilder.Append("IsReceipt=@IsReceipt,");
			stringBuilder.Append("GongWenStatus=@GongWenStatus,");
			stringBuilder.Append("NowNode=@NowNode,");
			stringBuilder.Append("AreaId=@AreaId,");
			stringBuilder.Append("AreaPath=@AreaPath,");
			stringBuilder.Append("IsOver=@IsOver");
			stringBuilder.Append(" where GongWenID=@GongWenID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GongWenTitle", SqlDbType.NVarChar, 50),
				new SqlParameter("@GongWenNO", SqlDbType.NVarChar, 50),
				new SqlParameter("@GongWenDept", SqlDbType.NVarChar, 50),
				new SqlParameter("@GongWenContent", SqlDbType.NText),
				new SqlParameter("@Views", SqlDbType.Int, 4),
				new SqlParameter("@IsGlobal", SqlDbType.Bit, 1),
				new SqlParameter("@LiuChengID", SqlDbType.Int, 4),
				new SqlParameter("@ReceiveUsers", SqlDbType.VarChar, -1),
				new SqlParameter("@SendUserID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SendTime", SqlDbType.DateTime),
				new SqlParameter("@UpdateTime", SqlDbType.DateTime),
				new SqlParameter("@CanForward", SqlDbType.Bit, 1),
				new SqlParameter("@IsReceipt", SqlDbType.Bit, 1),
				new SqlParameter("@GongWenStatus", SqlDbType.Int, 4),
				new SqlParameter("@NowNode", SqlDbType.Int, 4),
				new SqlParameter("@AreaId", SqlDbType.Int, 4),
				new SqlParameter("@AreaPath", SqlDbType.VarChar, 50),
				new SqlParameter("@IsOver", SqlDbType.Bit, 1),
				new SqlParameter("@GongWenID", SqlDbType.Int, 4)
			};
			array[0].Value = model.GongWenTitle;
			array[1].Value = model.GongWenNO;
			array[2].Value = model.GongWenDept;
			array[3].Value = model.GongWenContent;
			array[4].Value = model.Views;
			array[5].Value = model.IsGlobal;
			array[6].Value = model.LiuChengID;
			array[7].Value = model.ReceiveUsers;
			array[8].Value = model.SendUserID;
			array[9].Value = model.SendTime;
			array[10].Value = model.UpdateTime;
			array[11].Value = model.CanForward;
			array[12].Value = model.IsReceipt;
			array[13].Value = model.GongWenStatus;
			array[14].Value = model.NowNode;
			array[15].Value = model.AreaId;
			array[16].Value = model.AreaPath;
			array[17].Value = model.IsOver;
			array[18].Value = model.GongWenID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060002EA RID: 746 RVA: 0x00033828 File Offset: 0x00031A28
		public bool Delete(int GongWenID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_GongWen ");
			stringBuilder.Append(" where GongWenID=@GongWenID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GongWenID", SqlDbType.Int, 4)
			};
			array[0].Value = GongWenID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060002EB RID: 747 RVA: 0x00033890 File Offset: 0x00031A90
		public bool DeleteList(string GongWenIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_GongWen ");
			stringBuilder.Append(" where GongWenID in (" + GongWenIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060002EC RID: 748 RVA: 0x000338DC File Offset: 0x00031ADC
		public OA_GongWen GetModel(int GongWenID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 GongWenID,GongWenTitle,GongWenNO,GongWenDept,GongWenContent,Views,IsGlobal,LiuChengID,ReceiveUsers,SendUserID,SendTime,UpdateTime,CanForward,IsReceipt,GongWenStatus,NowNode,AreaId,AreaPath,IsOver from OA_GongWen ");
			stringBuilder.Append(" where GongWenID=@GongWenID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GongWenID", SqlDbType.Int, 4)
			};
			array[0].Value = GongWenID;
			new OA_GongWen();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060002ED RID: 749 RVA: 0x0003397C File Offset: 0x00031B7C
		public OA_GongWen DataRowToModel(DataRow row)
		{
			OA_GongWen oa_GongWen = new OA_GongWen();
			if (row != null)
			{
				if (row["GongWenID"] != null && row["GongWenID"].ToString() != "")
				{
					oa_GongWen.GongWenID = int.Parse(row["GongWenID"].ToString());
				}
				if (row["GongWenTitle"] != null)
				{
					oa_GongWen.GongWenTitle = row["GongWenTitle"].ToString();
				}
				if (row["GongWenNO"] != null)
				{
					oa_GongWen.GongWenNO = row["GongWenNO"].ToString();
				}
				if (row["GongWenDept"] != null)
				{
					oa_GongWen.GongWenDept = row["GongWenDept"].ToString();
				}
				if (row["GongWenContent"] != null)
				{
					oa_GongWen.GongWenContent = row["GongWenContent"].ToString();
				}
				if (row["Views"] != null && row["Views"].ToString() != "")
				{
					oa_GongWen.Views = new int?(int.Parse(row["Views"].ToString()));
				}
				if (row["IsGlobal"] != null && row["IsGlobal"].ToString() != "")
				{
					if (row["IsGlobal"].ToString() == "1" || row["IsGlobal"].ToString().ToLower() == "true")
					{
						oa_GongWen.IsGlobal = true;
					}
					else
					{
						oa_GongWen.IsGlobal = false;
					}
				}
				if (row["LiuChengID"] != null && row["LiuChengID"].ToString() != "")
				{
					oa_GongWen.LiuChengID = new int?(int.Parse(row["LiuChengID"].ToString()));
				}
				if (row["ReceiveUsers"] != null)
				{
					oa_GongWen.ReceiveUsers = row["ReceiveUsers"].ToString();
				}
				if (row["SendUserID"] != null && row["SendUserID"].ToString() != "")
				{
					oa_GongWen.SendUserID = new Guid(row["SendUserID"].ToString());
				}
				if (row["SendTime"] != null && row["SendTime"].ToString() != "")
				{
					oa_GongWen.SendTime = new DateTime?(DateTime.Parse(row["SendTime"].ToString()));
				}
				if (row["UpdateTime"] != null && row["UpdateTime"].ToString() != "")
				{
					oa_GongWen.UpdateTime = new DateTime?(DateTime.Parse(row["UpdateTime"].ToString()));
				}
				if (row["CanForward"] != null && row["CanForward"].ToString() != "")
				{
					if (row["CanForward"].ToString() == "1" || row["CanForward"].ToString().ToLower() == "true")
					{
						oa_GongWen.CanForward = true;
					}
					else
					{
						oa_GongWen.CanForward = false;
					}
				}
				if (row["IsReceipt"] != null && row["IsReceipt"].ToString() != "")
				{
					if (row["IsReceipt"].ToString() == "1" || row["IsReceipt"].ToString().ToLower() == "true")
					{
						oa_GongWen.IsReceipt = true;
					}
					else
					{
						oa_GongWen.IsReceipt = false;
					}
				}
				if (row["GongWenStatus"] != null && row["GongWenStatus"].ToString() != "")
				{
					oa_GongWen.GongWenStatus = new int?(int.Parse(row["GongWenStatus"].ToString()));
				}
				if (row["NowNode"] != null && row["NowNode"].ToString() != "")
				{
					oa_GongWen.NowNode = new int?(int.Parse(row["NowNode"].ToString()));
				}
				if (row["AreaId"] != null && row["AreaId"].ToString() != "")
				{
					oa_GongWen.AreaId = new int?(int.Parse(row["AreaId"].ToString()));
				}
				if (row["AreaPath"] != null)
				{
					oa_GongWen.AreaPath = row["AreaPath"].ToString();
				}
				if (row["IsOver"] != null && row["IsOver"].ToString() != "")
				{
					if (row["IsOver"].ToString() == "1" || row["IsOver"].ToString().ToLower() == "true")
					{
						oa_GongWen.IsOver = true;
					}
					else
					{
						oa_GongWen.IsOver = false;
					}
				}
			}
			return oa_GongWen;
		}

		// Token: 0x060002EE RID: 750 RVA: 0x00033EC8 File Offset: 0x000320C8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select GongWenID,GongWenTitle,GongWenNO,GongWenDept,GongWenContent,Views,IsGlobal,LiuChengID,ReceiveUsers,SendUserID,SendTime,UpdateTime,CanForward,IsReceipt,GongWenStatus,NowNode,AreaId,AreaPath,IsOver ");
			stringBuilder.Append(" FROM OA_GongWen ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002EF RID: 751 RVA: 0x00033F24 File Offset: 0x00032124
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" GongWenID,GongWenTitle,GongWenNO,GongWenDept,GongWenContent,Views,IsGlobal,LiuChengID,ReceiveUsers,SendUserID,SendTime,UpdateTime,CanForward,IsReceipt,GongWenStatus,NowNode,AreaId,AreaPath,IsOver ");
			stringBuilder.Append(" FROM OA_GongWen ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x00033FBC File Offset: 0x000321BC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_GongWen ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x00034018 File Offset: 0x00032218
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			if (!string.IsNullOrEmpty(orderby.Trim()))
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.GongWenID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OA_GongWen T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x000340CC File Offset: 0x000322CC
		public string GetGongWenLiuCheng(string gongwenId)
		{
			string result = "暂无流程";
			OA_GongWen model = this.GetModel(int.Parse(gongwenId));
			OA_LiuCheng oa_LiuCheng = new OA_LiuCheng();
			if (model != null)
			{
				if (model.IsGlobal)
				{
					result = "全员公文";
				}
				else if (model.LiuChengID > 0)
				{
					result = oa_LiuCheng.GetModel(model.LiuChengID.Value).LiuChengName;
				}
				else if (model.ReceiveUsers != "")
				{
					result = "内部流转";
				}
				else if (model.IsReceipt && model.GongWenStatus == 3)
				{
					result = "下发公文";
				}
			}
			return result;
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x0003418C File Offset: 0x0003238C
		public string GetGongWenLiuChengDetail(string gongwenId)
		{
			string text = "暂无流程";
			OA_GongWen model = this.GetModel(int.Parse(gongwenId));
			OA_LiuCheng oa_LiuCheng = new OA_LiuCheng();
			new UserInfos();
			if (model != null)
			{
				if (model.IsGlobal)
				{
					text = "全员";
				}
				else if (model.LiuChengID > 0)
				{
					if (model.NowNode > 0)
					{
						text = oa_LiuCheng.GetModel(model.NowNode.Value).LiuChengName;
					}
					else
					{
						text = "审核通过后转入流程";
					}
				}
				else if (model.ReceiveUsers != "")
				{
					text = "";
					foreach (string text2 in model.ReceiveUsers.Split(new char[]
					{
						','
					}))
					{
						if (!string.IsNullOrWhiteSpace(text2))
						{
							text = text + new aspnet_Users().GetCName(new Guid(text2)) + ",";
						}
					}
					if (text != "")
					{
						text = text.Remove(text.Length - 1, 1);
					}
					string[] array;
					if (array.Length > 10)
					{
						text = string.Concat(new object[]
						{
							"<a href=javascript:void(0); title=",
							text,
							">共",
							array.Length,
							"人</a>"
						});
					}
				}
				else if (model.GongWenStatus == 3 && model.IsReceipt)
				{
					int recordCount = new OA_GongWen_Check().GetRecordCount("GongWenID=" + model.GongWenID);
					text = "共" + recordCount + "位接收人";
				}
			}
			return text;
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x00034374 File Offset: 0x00032574
		public string GetStatus(string status, bool color)
		{
			if (status != null)
			{
				if (!(status == "0"))
				{
					if (status == "1")
					{
						return "流转中";
					}
					if (status == "2")
					{
						if (color)
						{
							return "<font color=green>已结束</font>";
						}
						return "已结束";
					}
				}
				else
				{
					if (color)
					{
						return "<font color=#999>审核中</font>";
					}
					return "审核中";
				}
			}
			return "";
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x000343D8 File Offset: 0x000325D8
		public void CheckLiuChengStatus(string gongwenId, bool isCheck)
		{
			OA_GongWen model = this.GetModel(int.Parse(gongwenId));
			OA_LiuCheng oa_LiuCheng = new OA_LiuCheng();
			OA_LiuCheng oa_LiuCheng2 = new OA_LiuCheng();
			OA_GongWen_Check oa_GongWen_Check = new OA_GongWen_Check();
			if (model != null)
			{
				if (model.IsGlobal)
				{
					return;
				}
				if (model.ReceiveUsers != "")
				{
					string[] array = model.ReceiveUsers.Split(new char[]
					{
						','
					}, StringSplitOptions.RemoveEmptyEntries);
					int num = array.Length;
					if (model.IsReceipt && model.GongWenStatus == 3)
					{
						bool flag = true;
						foreach (string text in array)
						{
							if (!string.IsNullOrEmpty(text))
							{
								int recordCount = oa_GongWen_Check.GetRecordCount(string.Concat(new object[]
								{
									"GongWenID=",
									model.GongWenID,
									" and CheckUser='",
									text,
									"' and IsPassed=1"
								}));
								if (recordCount <= 0)
								{
									flag = false;
									break;
								}
							}
						}
						if (flag)
						{
							model.GongWenStatus = new int?(2);
							this.Update(model);
							return;
						}
					}
					else
					{
						int recordCount2 = oa_GongWen_Check.GetRecordCount("GongWenID=" + model.GongWenID + " and IsCheck=0");
						int recordCount3 = oa_GongWen_Check.GetRecordCount("GongWenID=" + model.GongWenID + " and IsCheck=1");
						if (recordCount2 == 0 && recordCount3 >= num)
						{
							model.GongWenStatus = new int?(2);
							this.Update(model);
							return;
						}
					}
				}
				else if (model.LiuChengID > 0)
				{
					bool flag2 = false;
					oa_LiuCheng2 = oa_LiuCheng.GetModel(model.NowNode.Value);
					if (oa_LiuCheng2.LiuChengType == 1)
					{
						flag2 = isCheck;
					}
					else if (oa_LiuCheng2.LiuChengType == 2)
					{
						int num2 = oa_LiuCheng2.CheckUsers.Split(new char[]
						{
							','
						}).Length - 1;
						int recordCount4 = oa_GongWen_Check.GetRecordCount(string.Concat(new object[]
						{
							"GongWenID=",
							model.GongWenID,
							" and LiuChengID=",
							oa_LiuCheng2.LiuChengID
						}));
						if (num2 == recordCount4)
						{
							flag2 = true;
						}
						this.Update(model);
					}
					if (flag2)
					{
						if (oa_LiuCheng2.IsOverNode)
						{
							model.GongWenStatus = new int?(2);
							this.Update(model);
							return;
						}
						int num3 = oa_LiuCheng.FindNextNode(model.NowNode.Value, model.LiuChengID.Value);
						if (num3 == 0)
						{
							model.GongWenStatus = new int?(2);
						}
						else
						{
							model.NowNode = new int?(num3);
						}
						this.Update(model);
					}
				}
			}
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x000346E0 File Offset: 0x000328E0
		public string GetStatusOfMine(string gongwenId, string userId)
		{
			OA_GongWen_Check oa_GongWen_Check = new OA_GongWen_Check();
			OA_GongWen_Check oa_GongWen_Check2 = new OA_GongWen_Check();
			OA_GongWen model = this.GetModel(int.Parse(gongwenId));
			string result;
			if (model.GongWenStatus == 1)
			{
				if (model.NowNode == 0)
				{
					List<OA_GongWen_Check> modelList = oa_GongWen_Check.GetModelList(string.Concat(new string[]
					{
						"GongWenID=",
						gongwenId,
						" and CheckUser='",
						userId,
						"'"
					}));
					if (modelList.Count > 0)
					{
						oa_GongWen_Check2 = modelList[0];
						if (oa_GongWen_Check2.IsCheck)
						{
							if (oa_GongWen_Check2.IsPassed)
							{
								if (oa_GongWen_Check2.IsToOther)
								{
									List<string> list = new List<string>();
									aspnet_Users aspnet_Users = new aspnet_Users();
									foreach (string text in oa_GongWen_Check2.OtherID.Split(new char[]
									{
										','
									}))
									{
										if (!string.IsNullOrEmpty(text))
										{
											list.Add(aspnet_Users.GetCName(new Guid(text)));
										}
									}
									result = "已查看/转交 " + string.Join(",", list) + " 处理";
								}
								else
								{
									result = "已查看/审核通过";
								}
							}
							else
							{
								result = "已查看/未审核通过";
							}
						}
						else
						{
							result = "已查看/未审核";
						}
					}
					else
					{
						result = "未查看";
					}
				}
				else
				{
					List<OA_GongWen_Check> modelList2 = oa_GongWen_Check.GetModelList(string.Concat(new object[]
					{
						"GongWenID=",
						gongwenId,
						" and CheckUser='",
						userId,
						"' and LiuChengID=",
						model.NowNode
					}));
					if (modelList2.Count > 0)
					{
						oa_GongWen_Check2 = modelList2[0];
						if (oa_GongWen_Check2.IsPassed)
						{
							result = "已查看/审核通过";
						}
						else
						{
							result = "已查看/未审核通过";
						}
					}
					else
					{
						result = "未查看";
					}
				}
			}
			else if (model.GongWenStatus == 3)
			{
				List<OA_GongWen_Check> modelList3 = oa_GongWen_Check.GetModelList(string.Concat(new string[]
				{
					"GongWenID=",
					gongwenId,
					" and CheckUser='",
					userId,
					"'"
				}));
				if (modelList3.Count > 0)
				{
					oa_GongWen_Check2 = modelList3[0];
					if (oa_GongWen_Check2.IsPassed)
					{
						result = "已回执";
					}
					else
					{
						result = "未回执";
					}
				}
				else
				{
					result = "未查看";
				}
			}
			else
			{
				result = "该公文未通过管理员审核";
			}
			return result;
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x0003498C File Offset: 0x00032B8C
		public string GetStatusOfMine(string gongwenId, string userId, string checkId)
		{
			OA_GongWen_Check oa_GongWen_Check = new OA_GongWen_Check();
			OA_GongWen_Check oa_GongWen_Check2 = new OA_GongWen_Check();
			OA_GongWen model = this.GetModel(int.Parse(gongwenId));
			string result;
			if (model.GongWenStatus == 1 || model.GongWenStatus == 2)
			{
				if (model.NowNode == 0)
				{
					string text = string.Concat(new string[]
					{
						"GongWenID=",
						gongwenId,
						" and CheckUser='",
						userId,
						"'"
					});
					if (!string.IsNullOrEmpty(checkId))
					{
						text = text + " and CheckID=" + checkId;
					}
					List<OA_GongWen_Check> modelList = oa_GongWen_Check.GetModelList(text);
					if (modelList.Count > 0)
					{
						oa_GongWen_Check2 = modelList[0];
						if (oa_GongWen_Check2.CheckTime != null)
						{
							if (oa_GongWen_Check2.IsCheck)
							{
								if (oa_GongWen_Check2.IsPassed)
								{
									if (oa_GongWen_Check2.IsToOther)
									{
										List<string> list = new List<string>();
										aspnet_Users aspnet_Users = new aspnet_Users();
										foreach (string text2 in oa_GongWen_Check2.OtherID.Split(new char[]
										{
											','
										}))
										{
											if (!string.IsNullOrEmpty(text2))
											{
												list.Add(aspnet_Users.GetCName(new Guid(text2)));
											}
										}
										result = "已查看/转交 " + string.Join(",", list) + " 处理";
									}
									else
									{
										result = "已查看/审核通过";
									}
								}
								else
								{
									result = "已查看/未审核通过";
								}
							}
							else
							{
								result = "已查看/未审核";
							}
						}
						else
						{
							result = "未查看";
						}
					}
					else
					{
						result = "未查看";
					}
				}
				else
				{
					List<OA_GongWen_Check> modelList2 = oa_GongWen_Check.GetModelList(string.Concat(new object[]
					{
						"GongWenID=",
						gongwenId,
						" and CheckUser='",
						userId,
						"' and LiuChengID=",
						model.NowNode
					}));
					if (modelList2.Count > 0)
					{
						oa_GongWen_Check2 = modelList2[0];
						if (oa_GongWen_Check2.IsPassed)
						{
							result = "已查看/审核通过";
						}
						else
						{
							result = "已查看/未审核通过";
						}
					}
					else
					{
						result = "未查看";
					}
				}
			}
			else if (model.GongWenStatus == 3)
			{
				List<OA_GongWen_Check> modelList3 = oa_GongWen_Check.GetModelList(string.Concat(new string[]
				{
					"GongWenID=",
					gongwenId,
					" and CheckUser='",
					userId,
					"'"
				}));
				if (modelList3.Count > 0)
				{
					oa_GongWen_Check2 = modelList3[0];
					if (oa_GongWen_Check2.IsPassed)
					{
						result = "已回执";
					}
					else
					{
						result = "未回执";
					}
				}
				else
				{
					result = "未查看";
				}
			}
			else
			{
				result = "该公文未通过审核";
			}
			return result;
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x00034C90 File Offset: 0x00032E90
		public bool GetCheckKey()
		{
			bool result = true;
			string text = "false";
			string a;
			if ((a = text.ToLower()) != null)
			{
				if (!(a == "true"))
				{
					if (!(a == "false"))
					{
						if (!(a == "0"))
						{
							if (a == "1")
							{
								result = true;
							}
						}
						else
						{
							result = false;
						}
					}
					else
					{
						result = false;
					}
				}
				else
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x00034CF4 File Offset: 0x00032EF4
		public bool CheckReviceUser(int gongwenId, string userId)
		{
			int recordCount = this.GetRecordCount(string.Concat(new string[]
			{
				"(ReceiveUsers like '%",
				userId,
				"%' or GongWenID in (SELECT GongWenID FROM OA_GongWen_Check WHERE CheckUser='",
				userId,
				"')) and GongWenID=",
				gongwenId.ToString()
			}));
			return recordCount > 0;
		}

		// Token: 0x060002FA RID: 762 RVA: 0x00034D44 File Offset: 0x00032F44
		public string GetReceipt(string gongwenId)
		{
			string result = "无";
			OA_GongWen model = this.GetModel(int.Parse(gongwenId));
			if (model != null && model.IsReceipt)
			{
				int recordCount = new OA_GongWen_Check().GetRecordCount("GongWenID=" + gongwenId + " and IsCheck=1");
				int num = new OA_GongWen_Check().GetRecordCount("GongWenID=" + gongwenId);
				if (model.ReceiveUsers != "")
				{
					int num2 = model.ReceiveUsers.Split(new char[]
					{
						','
					}, StringSplitOptions.RemoveEmptyEntries).Length;
					num = ((num2 > num) ? num2 : num);
				}
				result = string.Concat(new object[]
				{
					"<a href=javascript:huizhi(",
					gongwenId,
					");>",
					recordCount,
					"/",
					num,
					"</a>"
				});
			}
			return result;
		}
	}
}
