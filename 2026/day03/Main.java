import java.io.File;
import java.util.ArrayList;
import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        Main m = new Main();
        System.out.println(m.p2());
    }

    public ArrayList<ArrayList<Character>> readInput() {
        ArrayList<ArrayList<Character>> output = new ArrayList<>();
        File file = new File("input.txt");
        try (Scanner sc = new Scanner(file)) {
            int i = 0;
            while (sc.hasNextLine()) {
                output.add(new ArrayList<>());
                String line = sc.nextLine();
                for (int j = 0; j < line.length(); j++) {
                    output.get(i).add(line.charAt(j));
                }
                i++;
            }
        } catch (Exception e) {

        }
        return output;
    }

    public int p1() {
        int squares = 0;
        ArrayList<ArrayList<Character>> input = readInput();
        for (int i = 0; i < input.size(); i++) {
            for (int j = 0; j < input.get(i).size(); j++) {
                if (input.get(i).get(j) == '#') {
                    for (int k = j + 1; k < input.get(i).size(); k++) {
                        if (k < input.get(i).size() && (i + (k - j)) < input.size()) {
                            if (input.get(i).get(k) == '#' && input.get(i + (k - j)).get(j) == '#'
                                    && input.get(i + (k - j)).get(k) == '#') {
                                squares++;
                            }
                        }
                    }
                }
            }
        }
        return squares;
    }

    public boolean neq(int i, int j, int i2, int j2) {
        if (i != i2 || j != j2) {
            return true;
        } else {
            return false;
        }
    }

    public int dist2(int i, int j, int i2, int j2) {
        int x = i2 - i;
        int y = j2 - j;
        return (x * x + y * y);
    }

    public boolean eq(int i, int j, int i2, int j2, int i3, int j3, int i4, int j4) {
        int x = dist2(i, j, i2, j2);
        int x2 = dist2(i2, j2, i3, j3);
        int x3 = dist2(i3, j3, i4, j4);
        int x4 = dist2(i4, j4, i, j);
        int x5 = dist2(i, j, i3, j3);
        int x6 = dist2(i2, j2, i4, j4);
        return (x == x2 && x2 == x3 && x3 == x4 && x5 > x && x6 > x);
    }

    public int p2() {
        int squares = 0;
        ArrayList<ArrayList<Character>> input = readInput();
        for (int i = 0; i < input.size(); i++) {
            for (int j = 0; j < input.get(i).size(); j++) {
                if (input.get(i).get(j) == '#') {
                    for (int i2 = 0; i2 < input.size(); i2++) {
                        for (int j2 = 0; j2 < input.get(i2).size(); j2++) {
                            if (input.get(i2).get(j2) == '#') {
                                for (int i3 = 0; i3 < input.size(); i3++) {
                                    for (int j3 = 0; j3 < input.get(i).size(); j3++) {
                                        if (input.get(i3).get(j3) == '#') {
                                            for (int i4 = 0; i4 < input.size(); i4++) {
                                                for (int j4 = 0; j4 < input.get(i4).size(); j4++) {
                                                    if (input.get(i4).get(j4) == '#') {
                                                        if (neq(i, j, i2, j2) && neq(i, j, i3, j3) && neq(i, j, i4, j4)
                                                                && neq(i2, j2, i3, j3) && neq(i2, j2, i4, j4)
                                                                && neq(i3, j3, i4, j4)) {

                                                            if (eq(i, j, i2, j2, i3, j3, i4, j4)) {
                                                                squares++;
                                                                System.out.println(i + "," + j);
                                                                System.out.println(i2 + "," + j2);
                                                                System.out.println(i3 + "," + j3);
                                                                System.out.println(i4 + "," + j4);
                                                                System.out.println("");
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        return squares / 8;
    }
}
