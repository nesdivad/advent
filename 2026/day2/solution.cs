using System.Text;

string input = "vbrvvbbvvrrbrgrgbvvvogobborbvbrggvvgrvbbvgbbbrrvbvbrgvvbrrbgbvbrovvvvoovvbvgorvvbvgbrbvbbrbrgrrrovvorbgrgbrvbvrrrvvvvrobbvrvborrrvbvrvvvorvrgbrbbbgvobbvvvgbobbggbggrrgbovogogvovogrogrvrgvbogbrgbgvorrboggvvvbvvggvvgggvbvorbrbvbvgbrrrvvbvbbgvvvbvbgbobgbgbvvrgroovrvbgbbrbrgbvvogvrrbgbbrvvvoorrrbbrgrgvggvvoovvgvogvbbgbvrvvvgrrbvbrovogbvvovgbgorbrggbrrbrvbrovbvvbrvorgvvrbgvvvoorbbgrvbbbrbrbbgvrrorvvrrbbbovgvrbvbrgbvbbvrvggrbovgbvvrvvvvovbvvorrrvvggogrbbvgbvovggbbgbrrvgrvvrrbovvrrbvvrvgvorobgvbobgrbggvvvbvgbggbrvvoovgbgvvrgrbvvvrrbborbbororvgvbbrrvvbbogrrvvbvobbrbbrvvbvvovvovbovbrbrgbgvbrgrvovvvvrgorrbgbbrgbbbbgrrbgrorrborvvbovovrbgogbgvbvbrrggrvbrbovrbvvrbrovgbgogvbovrrvrgbgrvvvrbggovbbbobbgogrvoovrgrrbobgvrbbbrvrbogbrrvbrovgggggbrovrbvvrbrrbgbvvbvorvbovgbgrgobobrobvvvgbggvboovrrvvbbbgbrvrbbvbbrbgrrbvvvbgvggoborvbbvboobgbbvbogbrrovoobbgvbrvgvborrgrrvvvbovovobrrbovgrvbrgvvgvvbovrgvobvrrvbrgbobbvvbbrgrorvrobbrbbvogbrvbbbvrgrovbvgvvoobobgogoogbbobggrbvrgvvrgbvvbvbgvbobroobobrbvrvbvrbgggovogvrgrbgrovrrvvbbgrrrgbvgrbobbv";
string route = "roygbv";
int startIndex = route.IndexOf('r');

// part 1
Console.WriteLine("Length of input: {0}", input.Length);

int distance = ComputeDistance(input, startIndex);

Console.WriteLine("Result, part 1: {0}", distance);

// part 2
IOrderedEnumerable<KeyValuePair<char, int>> entries = input
    .CountBy(x => x)
    .OrderByDescending(x => ComputeSingleDistance(x.Key, startIndex));

StringBuilder sb = new();

foreach ((char key, int value) in entries)
{
    Console.WriteLine("Count for '{0}': {1}", key, value);
    string temp = string.Join("", Enumerable.Repeat(key, value));
    sb.Append(temp);
}

distance = ComputeDistance(sb.ToString(), startIndex);

Console.WriteLine("Result, part 2: {0}", distance);

// utils
int ComputeSingleDistance(char c, int startIndex)
{
    int distance = 0;

    do
    {
        startIndex++;
        distance++;
    } 
    while (c != route[startIndex % route.Length]);

    return distance;
}

int ComputeDistance(string input, int startIndex)
{
    int distance = 0, i = 0;

    while (i < input.Length)
    {
        var result = ComputeSingleDistance(input[i], startIndex);

        distance += result;
        startIndex += result;
        i++;
    }

    return distance;
}

