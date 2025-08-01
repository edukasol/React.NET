namespace React.Sample.RazorPage.Common
{
	public static class HttpContextExtensions
	{
		public static TService? GetService<TService>(this HttpContext context)
		{
			return (TService?)context.RequestServices.GetService(typeof(TService));
		}
	}
}
