using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x0200004F RID: 79
	public class xy_app_msg_cate
	{
		// Token: 0x0600043C RID: 1084 RVA: 0x0003CCD4 File Offset: 0x0003AED4
		public bool Exists(string id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from xy_app_msg_cate");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.NVarChar, 50)
			};
			array[0].Value = id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x0003CD34 File Offset: 0x0003AF34
		public bool Add(xy_app_msg_cate model)
		{
			int num = 0;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into xy_app_msg_cate(");
			stringBuilder.Append("id,name,template,pId,icon,color,isShow,setting,pageUrl,msgPcUrl,msgAppUrl)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@id,@name,@template,@pId,@path,@depth,@orderId,@icon,@color,@isShow,@setting,@pageUrl,@msgPcUrl,@msgAppUrl)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.NVarChar, 50),
				new SqlParameter("@name", SqlDbType.NVarChar, 50),
				new SqlParameter("@template", SqlDbType.NVarChar, -1),
				new SqlParameter("@pId", SqlDbType.NVarChar, 50),
				new SqlParameter("@icon", SqlDbType.NVarChar, 50),
				new SqlParameter("@color", SqlDbType.NVarChar, 50),
				new SqlParameter("@isShow", SqlDbType.Int, 4),
				new SqlParameter("@setting", SqlDbType.NVarChar, -1),
				new SqlParameter("@pageUrl", SqlDbType.NVarChar, 255),
				new SqlParameter("@msgPcUrl", SqlDbType.NVarChar, 255),
				new SqlParameter("@msgAppUrl", SqlDbType.NVarChar, 255)
			};
			array[0].Value = model.id;
			array[1].Value = model.name;
			array[2].Value = model.template;
			array[3].Value = model.pId;
			array[4].Value = model.icon;
			array[5].Value = model.color;
			array[6].Value = model.isShow;
			array[7].Value = model.setting;
			array[8].Value = model.pageUrl;
			array[9].Value = model.msgPcUrl;
			array[10].Value = model.msgAppUrl;
			string storedProcName = "UP_xy_app_msg_cate_ADD";
			IDataParameter[] parameters = array;
			object obj = DbHelperSQL.RunProcedure(storedProcName, parameters, out num, null);
			return num > 0;
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x0003CF20 File Offset: 0x0003B120
		public bool Update(xy_app_msg_cate model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update xy_app_msg_cate set ");
			stringBuilder.Append("name=@name,");
			stringBuilder.Append("template=@template,");
			stringBuilder.Append("pId=@pId,");
			stringBuilder.Append("path=@path,");
			stringBuilder.Append("depth=@depth,");
			stringBuilder.Append("orderId=@orderId,");
			stringBuilder.Append("icon=@icon,");
			stringBuilder.Append("color=@color,");
			stringBuilder.Append("isShow=@isShow,");
			stringBuilder.Append("setting=@setting,");
			stringBuilder.Append("pageUrl=@pageUrl,");
			stringBuilder.Append("msgPcUrl=@msgPcUrl,");
			stringBuilder.Append("msgAppUrl=@msgAppUrl");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@name", SqlDbType.NVarChar, 50),
				new SqlParameter("@template", SqlDbType.NVarChar, -1),
				new SqlParameter("@pId", SqlDbType.NVarChar, 50),
				new SqlParameter("@path", SqlDbType.NVarChar, 50),
				new SqlParameter("@depth", SqlDbType.Int, 4),
				new SqlParameter("@orderId", SqlDbType.Int, 4),
				new SqlParameter("@icon", SqlDbType.NVarChar, 50),
				new SqlParameter("@color", SqlDbType.NVarChar, 50),
				new SqlParameter("@isShow", SqlDbType.Int, 4),
				new SqlParameter("@setting", SqlDbType.NVarChar, -1),
				new SqlParameter("@pageUrl", SqlDbType.NVarChar, 255),
				new SqlParameter("@msgPcUrl", SqlDbType.NVarChar, 255),
				new SqlParameter("@msgAppUrl", SqlDbType.NVarChar, 255),
				new SqlParameter("@id", SqlDbType.NVarChar, 50)
			};
			array[0].Value = model.name;
			array[1].Value = model.template;
			array[2].Value = model.pId;
			array[3].Value = model.path;
			array[4].Value = model.depth;
			array[5].Value = model.orderId;
			array[6].Value = model.icon;
			array[7].Value = model.color;
			array[8].Value = model.isShow;
			array[9].Value = model.setting;
			array[10].Value = model.pageUrl;
			array[11].Value = model.msgPcUrl;
			array[12].Value = model.msgAppUrl;
			array[13].Value = model.id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x0003D1F0 File Offset: 0x0003B3F0
		public bool Delete(string id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xy_app_msg_cate ");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.NVarChar, 50)
			};
			array[0].Value = id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x0003D264 File Offset: 0x0003B464
		public bool DeleteList(string idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xy_app_msg_cate ");
			stringBuilder.Append(" where id in (" + idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x0003D2BC File Offset: 0x0003B4BC
		public xy_app_msg_cate GetModel(string id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 id,name,template,pId,path,depth,orderId,icon,color,isShow,setting,pageUrl,msgPcUrl,msgAppUrl from xy_app_msg_cate ");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.NVarChar, 50)
			};
			array[0].Value = id;
			xy_app_msg_cate xy_app_msg_cate = new xy_app_msg_cate();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			xy_app_msg_cate result;
			if (flag)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x0003D368 File Offset: 0x0003B568
		public xy_app_msg_cate DataRowToModel(DataRow row)
		{
			xy_app_msg_cate xy_app_msg_cate = new xy_app_msg_cate();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["id"] != null;
				if (flag2)
				{
					xy_app_msg_cate.id = row["id"].ToString();
				}
				bool flag3 = row["name"] != null;
				if (flag3)
				{
					xy_app_msg_cate.name = row["name"].ToString();
				}
				bool flag4 = row["template"] != null;
				if (flag4)
				{
					xy_app_msg_cate.template = row["template"].ToString();
				}
				bool flag5 = row["pId"] != null;
				if (flag5)
				{
					xy_app_msg_cate.pId = row["pId"].ToString();
				}
				bool flag6 = row["path"] != null;
				if (flag6)
				{
					xy_app_msg_cate.path = row["path"].ToString();
				}
				bool flag7 = row["depth"] != null && row["depth"].ToString() != "";
				if (flag7)
				{
					xy_app_msg_cate.depth = new int?(int.Parse(row["depth"].ToString()));
				}
				bool flag8 = row["orderId"] != null && row["orderId"].ToString() != "";
				if (flag8)
				{
					xy_app_msg_cate.orderId = new int?(int.Parse(row["orderId"].ToString()));
				}
				bool flag9 = row["icon"] != null;
				if (flag9)
				{
					xy_app_msg_cate.icon = row["icon"].ToString();
				}
				bool flag10 = row["color"] != null;
				if (flag10)
				{
					xy_app_msg_cate.color = row["color"].ToString();
				}
				bool flag11 = row["isShow"] != null && row["isShow"].ToString() != "";
				if (flag11)
				{
					xy_app_msg_cate.isShow = new int?(int.Parse(row["isShow"].ToString()));
				}
				bool flag12 = row["setting"] != null;
				if (flag12)
				{
					xy_app_msg_cate.setting = row["setting"].ToString();
				}
				bool flag13 = row["pageUrl"] != null;
				if (flag13)
				{
					xy_app_msg_cate.pageUrl = row["pageUrl"].ToString();
				}
				bool flag14 = row["msgPcUrl"] != null;
				if (flag14)
				{
					xy_app_msg_cate.msgPcUrl = row["msgPcUrl"].ToString();
				}
				bool flag15 = row["msgAppUrl"] != null;
				if (flag15)
				{
					xy_app_msg_cate.msgAppUrl = row["msgAppUrl"].ToString();
				}
			}
			return xy_app_msg_cate;
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x0003D674 File Offset: 0x0003B874
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select id,name,template,pId,path,depth,orderId,icon,color,isShow,setting,pageUrl,msgPcUrl,msgAppUrl ");
			stringBuilder.Append(" FROM xy_app_msg_cate ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x0003D6D8 File Offset: 0x0003B8D8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" id,name,template,pId,path,depth,orderId,icon,color,isShow,setting,pageUrl,msgPcUrl,msgAppUrl ");
			stringBuilder.Append(" FROM xy_app_msg_cate ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x0003D77C File Offset: 0x0003B97C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM xy_app_msg_cate ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			bool flag2 = single == null;
			int result;
			if (flag2)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x0003D7EC File Offset: 0x0003B9EC
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			bool flag = !string.IsNullOrEmpty(orderby.Trim());
			if (flag)
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from xy_app_msg_cate T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x0003D8B8 File Offset: 0x0003BAB8
		public object MoveUp(string Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", Id)
			};
			string storedProcName = "UP_xy_app_msg_cate_moveup";
			IDataParameter[] parameters = array;
			return DbHelperSQL.RunProcedure(storedProcName, parameters, null);
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x0003D8F0 File Offset: 0x0003BAF0
		public object MoveDown(string Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", Id)
			};
			string storedProcName = "UP_xy_app_msg_cate_movedown";
			IDataParameter[] parameters = array;
			return DbHelperSQL.RunProcedure(storedProcName, parameters, null);
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x0003D928 File Offset: 0x0003BB28
		public bool Del(string Id)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.NVarChar, 50)
			};
			array[0].Value = Id;
			string storedProcName = "UP_xy_app_msg_cate_Delete";
			IDataParameter[] parameters = array;
			DbHelperSQL.RunProcedure(storedProcName, parameters, out num, null);
			return num > 0;
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x0003D984 File Offset: 0x0003BB84
		public string GetMaxModuleId(string pId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@pId", SqlDbType.NVarChar, 50)
			};
			array[0].Value = pId;
			stringBuilder.Append("select MAX(Id) FROM xy_app_msg_cate where pId=@pId");
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			bool flag = single == null;
			string result;
			if (flag)
			{
				result = "";
			}
			else
			{
				result = single.ToString();
			}
			return result;
		}
	}
}
