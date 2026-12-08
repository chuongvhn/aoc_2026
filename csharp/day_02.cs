
var input_file = "csharp\\day_02_input.txt";

static String geProgramSteps(string input_file)
{
    StreamReader sr = File.OpenText(input_file);
    return sr.ReadLine()?.ToString();

}

uint getDistanceAndUpdateCurrentPos(char step, uint current_pos)
{
    uint ret = 0;

    return ret;
}



var steps = geProgramSteps(input_file);

//part 1
{
    var distance_manager = new DistanceManager();
    uint distance = 0U;
    foreach (var step in steps)
    {
        distance += distance_manager.getDistance(step);
        var temp = (uint)distance;
    }
    Console.WriteLine($"distance: {distance}");
}

//part 2
{
    var distance_manager = new DistanceManager();
    uint distance = 0U;
    var rearrange_steps = distance_manager.rearrange(steps);
    foreach (var step in rearrange_steps)
    {
        distance += distance_manager.getDistance(step);
        var temp = (uint)distance;
    }
    Console.WriteLine($"distance: {distance}");
}



public class DistanceManager
{
    public uint getDistance(char step)
    {
        uint ret = 0;
        foreach (var name in fixed_pattern )
        {
            if(step == name)
            {
                var how_far_to_go = (uint)fixed_pattern.IndexOf(name);
                if (how_far_to_go == current_pos)
                {
                    return 6;
                }

                if (how_far_to_go > current_pos)
                {
                    ret = how_far_to_go - current_pos;
                    current_pos = how_far_to_go;
                    return ret;
                }

                if (how_far_to_go < current_pos)
                {
                    ret = 6 - current_pos + how_far_to_go;
                    current_pos = how_far_to_go;
                    return ret;
                }
                
            }
           
        }

        return ret;
    }

    public string rearrange(string program)
    {
        //r->v->b->g->y->o
        string ret = new string("");
        foreach (var fixed_step in "rvbgyo")
        {
            uint cnt = 0;
            foreach (var step in program)
            {
                if (step == fixed_step)
                {
                    cnt += 1;
                }

            }

            while(cnt > 0)
            {
                ret += fixed_step;
                cnt--;
            }
        }
        

        return ret;
    }

    private uint current_pos = 0U;
    private const string fixed_pattern = "roygbv";

}
