using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using Newtonsoft.Json;
using OA.Model;
using YunEdu.BLL;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace OA.BLL
{
	// Token: 0x02000017 RID: 23
	public class OA_Flow_CheckUser
	{
		// Token: 0x06000104 RID: 260 RVA: 0x00011298 File Offset: 0x0000F498
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_Flow_CheckUser");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000105 RID: 261 RVA: 0x000112F8 File Offset: 0x0000F4F8
		public bool Add(OA_Flow_CheckUser model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_Flow_CheckUser(");
			stringBuilder.Append("Id,CheckUser,FlowGroupId,FlowCode,LastEditor,LastEditTime,Checktype,Carboncopy,Title)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@CheckUser,@FlowGroupId,@FlowCode,@LastEditor,@LastEditTime,@Checktype,@Carboncopy,@Title)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CheckUser", SqlDbType.NVarChar, -1),
				new SqlParameter("@FlowGroupId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FlowCode", SqlDbType.NVarChar, 3),
				new SqlParameter("@LastEditor", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LastEditTime", SqlDbType.DateTime),
				new SqlParameter("@Checktype", SqlDbType.Int, 4),
				new SqlParameter("@Carboncopy", SqlDbType.NVarChar, -1),
				new SqlParameter("@Title", SqlDbType.NVarChar, 50)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.CheckUser;
			array[2].Value = model.FlowGroupId;
			array[3].Value = model.FlowCode;
			array[4].Value = model.LastEditor;
			array[5].Value = model.LastEditTime;
			array[6].Value = model.Checktype;
			array[7].Value = model.Carboncopy;
			array[8].Value = model.Title;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00011484 File Offset: 0x0000F684
		public bool Update(OA_Flow_CheckUser model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_Flow_CheckUser set ");
			stringBuilder.Append("CheckUser=@CheckUser,");
			stringBuilder.Append("FlowGroupId=@FlowGroupId,");
			stringBuilder.Append("FlowCode=@FlowCode,");
			stringBuilder.Append("LastEditor=@LastEditor,");
			stringBuilder.Append("LastEditTime=@LastEditTime,");
			stringBuilder.Append("Checktype=@Checktype,");
			stringBuilder.Append("Carboncopy=@Carboncopy,");
			stringBuilder.Append("Title=@Title");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CheckUser", SqlDbType.NVarChar, -1),
				new SqlParameter("@FlowGroupId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FlowCode", SqlDbType.NVarChar, 3),
				new SqlParameter("@LastEditor", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LastEditTime", SqlDbType.DateTime),
				new SqlParameter("@Checktype", SqlDbType.Int, 4),
				new SqlParameter("@Carboncopy", SqlDbType.NVarChar, -1),
				new SqlParameter("@Title", SqlDbType.NVarChar, 50),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.CheckUser;
			array[1].Value = model.FlowGroupId;
			array[2].Value = model.FlowCode;
			array[3].Value = model.LastEditor;
			array[4].Value = model.LastEditTime;
			array[5].Value = model.Checktype;
			array[6].Value = model.Carboncopy;
			array[7].Value = model.Title;
			array[8].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00011658 File Offset: 0x0000F858
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Flow_CheckUser ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000108 RID: 264 RVA: 0x000116C0 File Offset: 0x0000F8C0
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Flow_CheckUser ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000109 RID: 265 RVA: 0x0001170C File Offset: 0x0000F90C
		public OA_Flow_CheckUser GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,CheckUser,FlowGroupId,FlowCode,LastEditor,LastEditTime,Checktype,Carboncopy,Title from OA_Flow_CheckUser ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			new OA_Flow_CheckUser();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x0600010A RID: 266 RVA: 0x000117AC File Offset: 0x0000F9AC
		public OA_Flow_CheckUser DataRowToModel(DataRow row)
		{
			OA_Flow_CheckUser oa_Flow_CheckUser = new OA_Flow_CheckUser();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					oa_Flow_CheckUser.Id = new Guid(row["Id"].ToString());
				}
				if (row["CheckUser"] != null)
				{
					oa_Flow_CheckUser.CheckUser = row["CheckUser"].ToString();
				}
				if (row["FlowGroupId"] != null && row["FlowGroupId"].ToString() != "")
				{
					oa_Flow_CheckUser.FlowGroupId = new Guid(row["FlowGroupId"].ToString());
				}
				if (row["FlowCode"] != null)
				{
					oa_Flow_CheckUser.FlowCode = row["FlowCode"].ToString();
				}
				if (row["LastEditor"] != null && row["LastEditor"].ToString() != "")
				{
					oa_Flow_CheckUser.LastEditor = new Guid(row["LastEditor"].ToString());
				}
				if (row["LastEditTime"] != null && row["LastEditTime"].ToString() != "")
				{
					oa_Flow_CheckUser.LastEditTime = DateTime.Parse(row["LastEditTime"].ToString());
				}
				if (row["Checktype"] != null && row["Checktype"].ToString() != "")
				{
					oa_Flow_CheckUser.Checktype = int.Parse(row["Checktype"].ToString());
				}
				if (row["Carboncopy"] != null)
				{
					oa_Flow_CheckUser.Carboncopy = row["Carboncopy"].ToString();
				}
				if (row["Title"] != null)
				{
					oa_Flow_CheckUser.Title = row["Title"].ToString();
				}
			}
			return oa_Flow_CheckUser;
		}

		// Token: 0x0600010B RID: 267 RVA: 0x000119A8 File Offset: 0x0000FBA8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,CheckUser,FlowGroupId,FlowCode,LastEditor,LastEditTime,Checktype,Carboncopy,Title ");
			stringBuilder.Append(" FROM OA_Flow_CheckUser ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00011A04 File Offset: 0x0000FC04
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,CheckUser,FlowGroupId,FlowCode,LastEditor,LastEditTime,Checktype,Carboncopy,Title ");
			stringBuilder.Append(" FROM OA_Flow_CheckUser ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600010D RID: 269 RVA: 0x00011A9C File Offset: 0x0000FC9C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_Flow_CheckUser ");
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

		// Token: 0x0600010E RID: 270 RVA: 0x00011AF8 File Offset: 0x0000FCF8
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
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OA_Flow_CheckUser T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00011BAC File Offset: 0x0000FDAC
		public string[] getcheckUser(Guid flowId, string flowcode, Guid applyId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" SELECT a.CheckUser  FROM  OA_Flow_CheckUser a  LEFT JOIN OA_Flow_InApproval c on c.FlowGroupId = a.FlowGroupId AND c.FlowCode = a.FlowCode ");
			stringBuilder.Append(" WHERE a.FlowGroupId =@flowId AND a.FlowCode =@flowcode ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@flowId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@flowcode", SqlDbType.NVarChar, 3)
			};
			array[0].Value = flowId;
			array[1].Value = flowcode;
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			string[] array2 = new string[]
			{
				"",
				""
			};
			List<Reciver> list = new List<Reciver>();
			List<string> list2 = new List<string>();
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				foreach (string text in dataSet.Tables[0].Rows[0]["CheckUser"].ToString().Split(new char[]
				{
					'|'
				}))
				{
					if (text != "")
					{
						YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(new Guid(text));
						if (model != null)
						{
							list2.Add(model.CName);
							list.Add(new Reciver
							{
								Name = model.CName,
								UserId = text
							});
						}
					}
				}
				array2[0] = string.Join(",", list2);
				array2[1] = JsonConvert.SerializeObject(list, new JsonSerializerSettings
				{
					NullValueHandling = NullValueHandling.Ignore
				}) + ",";
			}
			return array2;
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00011D58 File Offset: 0x0000FF58
		public bool Deletebyflowid(Guid flowid)
		{
			int num = DbHelperSQL.ExecuteSqlTran(new ArrayList
			{
				string.Format("DELETE from  OA_Flow_CheckUser where FlowGroupId='{0}'", flowid)
			}, null);
			return num > 0;
		}
	}
}
