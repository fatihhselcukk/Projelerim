public class FwUpdateResult
{
	public bool Success { get; set; }

	public string Output { get; set; }

	public string Error { get; set; }

	public static FwUpdateResult Ok(string output)
	{
		return new FwUpdateResult
		{
			Success = true,
			Output = (output ?? ""),
			Error = ""
		};
	}

	public static FwUpdateResult Fail(string output, string error)
	{
		return new FwUpdateResult
		{
			Success = false,
			Output = (output ?? ""),
			Error = (error ?? "")
		};
	}
}
