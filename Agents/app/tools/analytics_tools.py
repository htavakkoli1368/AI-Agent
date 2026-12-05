
import json

from agents import function_tool

from app.services.commerce_api_client import commerce_api_client


@function_tool
async def execute_sales_sql(sql: str) -> str:
    """
    Execute a read-only SQL Server query for sales analytics.

    The query is validated and executed by the ASP.NET Core API.
    Only approved reporting tables can be queried.
    """

    try:
        result = await commerce_api_client.execute_analytics_query(sql)

        return json.dumps(
            result,
            ensure_ascii=False,
            default=str
        )

    except Exception:
        return json.dumps(
            {
                "error": "The analytics query could not be executed."
            },
            ensure_ascii=False
        )
