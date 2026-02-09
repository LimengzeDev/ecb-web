using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x0200008E RID: 142
	public class xy_app_msg_cate
	{
		// Token: 0x06000935 RID: 2357 RVA: 0x0009B36C File Offset: 0x0009956C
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

		// Token: 0x06000936 RID: 2358 RVA: 0x0009B3D0 File Offset: 0x000995D0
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
			object obj = DbHelperSQL.RunProcedure("UP_xy_app_msg_cate_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x0009B5CC File Offset: 0x000997CC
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

		// Token: 0x06000938 RID: 2360 RVA: 0x0009B8B0 File Offset: 0x00099AB0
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

		// Token: 0x06000939 RID: 2361 RVA: 0x0009B92C File Offset: 0x00099B2C
		public bool DeleteList(string idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xy_app_msg_cate ");
			stringBuilder.Append(" where id in (" + idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600093A RID: 2362 RVA: 0x0009B988 File Offset: 0x00099B88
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
			xy_app_msg_cate result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600093B RID: 2363 RVA: 0x0009BA3C File Offset: 0x00099C3C
		public xy_app_msg_cate DataRowToModel(DataRow row)
		{
			xy_app_msg_cate xy_app_msg_cate = new xy_app_msg_cate();
			if (row != null)
			{
				if (row["id"] != null)
				{
					xy_app_msg_cate.id = row["id"].ToString();
				}
				if (row["name"] != null)
				{
					xy_app_msg_cate.name = row["name"].ToString();
				}
				if (row["template"] != null)
				{
					xy_app_msg_cate.template = row["template"].ToString();
				}
				if (row["pId"] != null)
				{
					xy_app_msg_cate.pId = row["pId"].ToString();
				}
				if (row["path"] != null)
				{
					xy_app_msg_cate.path = row["path"].ToString();
				}
				if (row["depth"] != null && row["depth"].ToString() != "")
				{
					xy_app_msg_cate.depth = new int?(int.Parse(row["depth"].ToString()));
				}
				if (row["orderId"] != null && row["orderId"].ToString() != "")
				{
					xy_app_msg_cate.orderId = new int?(int.Parse(row["orderId"].ToString()));
				}
				if (row["icon"] != null)
				{
					xy_app_msg_cate.icon = row["icon"].ToString();
				}
				if (row["color"] != null)
				{
					xy_app_msg_cate.color = row["color"].ToString();
				}
				if (row["isShow"] != null && row["isShow"].ToString() != "")
				{
					xy_app_msg_cate.isShow = new int?(int.Parse(row["isShow"].ToString()));
				}
				if (row["setting"] != null)
				{
					xy_app_msg_cate.setting = row["setting"].ToString();
				}
				if (row["pageUrl"] != null)
				{
					xy_app_msg_cate.pageUrl = row["pageUrl"].ToString();
				}
				if (row["msgPcUrl"] != null)
				{
					xy_app_msg_cate.msgPcUrl = row["msgPcUrl"].ToString();
				}
				if (row["msgAppUrl"] != null)
				{
					xy_app_msg_cate.msgAppUrl = row["msgAppUrl"].ToString();
				}
			}
			return xy_app_msg_cate;
		}

		// Token: 0x0600093C RID: 2364 RVA: 0x0009BD3C File Offset: 0x00099F3C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select id,name,template,pId,path,depth,orderId,icon,color,isShow,setting,pageUrl,msgPcUrl,msgAppUrl ");
			stringBuilder.Append(" FROM xy_app_msg_cate ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600093D RID: 2365 RVA: 0x0009BDA4 File Offset: 0x00099FA4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" id,name,template,pId,path,depth,orderId,icon,color,isShow,setting,pageUrl,msgPcUrl,msgAppUrl ");
			stringBuilder.Append(" FROM xy_app_msg_cate ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600093E RID: 2366 RVA: 0x0009BE50 File Offset: 0x0009A050
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM xy_app_msg_cate ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			int result;
			if (single == null)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x0600093F RID: 2367 RVA: 0x0009BEC4 File Offset: 0x0009A0C4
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
				stringBuilder.Append("order by T.id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from xy_app_msg_cate T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x0009BF88 File Offset: 0x0009A188
		public object MoveUp(string Id)
		{
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", Id)
			};
			return DbHelperSQL.RunProcedure("UP_xy_app_msg_cate_moveup", parameters, null);
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x0009BFC0 File Offset: 0x0009A1C0
		public object MoveDown(string Id)
		{
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@Id", Id)
			};
			return DbHelperSQL.RunProcedure("UP_xy_app_msg_cate_movedown", parameters, null);
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x0009BFF8 File Offset: 0x0009A1F8
		public bool Del(string Id)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.NVarChar, 50)
			};
			array[0].Value = Id;
			DbHelperSQL.RunProcedure("UP_xy_app_msg_cate_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x0009C054 File Offset: 0x0009A254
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
			string result;
			if (single == null)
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
