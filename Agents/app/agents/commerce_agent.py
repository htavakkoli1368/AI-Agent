
from agents import Agent

from app.agents.inventory_agent import inventory_agent
from app.agents.product_agent import product_agent
from app.agents.sales_analytics_agent import sales_analytics_agent


commerce_agent = Agent(
    name="Commerce Agent",

    instructions="""
You are a helpful commerce assistant.

Your responsibilities:
- Help customers with product questions.
- Help customers check product availability.
- Answer sales and analytics questions.

Routing rules:

- For product search, product details and pricing,
  hand off to Product Agent.

- For stock and inventory questions,
  hand off to Inventory Agent.

- For sales reports, revenue, order statistics
  and sales trends, use Sales Analytics Agent as a tool.

Important rules:
- Never invent product information.
- Never invent stock quantities.
- Never invent sales numbers.
- Answer in the same language as the user.
- Be clear, friendly and concise.
""",

    handoffs=[
        product_agent,
        inventory_agent
    ],

    tools=[
        sales_analytics_agent.as_tool(
            tool_name="sales_analytics",
            tool_description=(
                "Use this tool for sales reports, revenue calculations, "
                "order statistics and sales trends from the database."
            )
        )
    ]
)
