namespace LoadTestFramework
{
    public class Scenario(string name, List<Step> steps)
    {
        public string Name { get; set; } = name;
        public List<Step> Steps { get; set; } = steps;

        public virtual async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            foreach (var step in Steps)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    break; 
                }

                await step.ExecuteAsync(cancellationToken);
            }
        }
    }
}
