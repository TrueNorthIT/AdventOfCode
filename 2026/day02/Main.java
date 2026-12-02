import java.util.ArrayList;

public class Main {
    public static void main(String[] args) {
        Main m = new Main();
        String input = "gvvggogbvogbbrrvgvrbgbbggrvorvoobovggoogorgvbvbrorgbvorogggbvvogogogbobvgrvbrbbgbbgorvvogbbogbgbbrgooobbgrgbvrggvvbovorbrvggrrvgbrogbbvbovbbrbrrggbvbvgorbvobbobbbrbrgvbggvgbobbgrvrbbrrobbgobobgrroooogbgbbgbgbvobogrorovogrbbvgggrgbggbrrrbvgrrgoggrgbrbgrbgrbvgbogorogvobovoggrvrroobbrorgrggogorbroggvrvrrrgbooogbrbbrbvrrgggbboovgrrbggvgrbboboorvggborboobvvgbgbgrbgrrbroobboobvrrgbgggrogborgrrgogoobrrrovgbbvobooggvggrgobogbbrrbbvobovggrgrovrgrrgrvboobvggovbggboorovbovgbbgoobbvbgorovgrrrvbbrovbbgbbgbbgogrbrbgbbgrogobbggbgoboogbbgggbbrbgvvrvbrrgbroorgbbgoorgbbbggbogbgovrgobbbvrgorrrggobooogbgbrbbbrobbovvbgooogbovbvbbroogbrvvbgrorbbovbrggboggrbbogvrrbbggggbrggggggboogrrovogbrbvbvbrrgogrgoobgbbooobrvrrvggovvggborogvbbroggbbbgrbogrrbobggbggrbovrbvbrrgrrrgobrgbgbobororbgbgvbbbvrrrorgobobovbogrobbrbgogvbobgovrgbgggvggrggbroogvvrvggobobrovrogrorvrborrgoggbrggbrggbgrgbbgbbggoggroogrbvbooorrbobvgbbogovgorvvgggvobovrbrgobvrrobbgbrrbrrrobbgrvrgorbbrbvbvobbogrbgbgrooobvbobgbgboggbrgggbbvbggoogrgrovogrggvbrrrrobrovgboorggrrrbvorgborvbgvvroggbrrrr";
        String waypoints = "roygbv";
        System.out.println(m.p2(input, waypoints));
    }

    public int p1(String input, String waypoints) {

        int dist = 0;
        int pos = 0;
        for (int i = 0; i < input.length(); i++) {
            pos++;
            dist++;
            while (input.charAt(i) != waypoints.charAt((pos % 6))) {
                pos++;
                dist++;
            }
        }
        return dist;
    }

    public int p2(String input, String waypoints) {
        int[] count = { 0, 0, 0, 0, 0, 0 };
        for (int i = 0; i < waypoints.length(); i++) {
            for (int j = 0; j < input.length(); j++) {
                if (input.charAt(j) == waypoints.charAt(i)) {
                    count[i]++;
                }
            }
        }
        String rearranged = "";
        for (int i = waypoints.length(); i > 0; i--) {
            for (int j = 0; j < count[i % 6]; j++) {
                rearranged = rearranged + waypoints.charAt(i % 6);
            }
        }
        return p1(rearranged, waypoints);
    }
}