import java.io.File;
import java.util.ArrayList;
import java.util.Scanner;

public class day3 {
    public static void main(String[] args) throws Exception {
        new day3().part1();
    }

    public ArrayList<String> readInputFile() throws Exception {
        File file = new File("input.txt");
        Scanner scanner = new Scanner(file);
        ArrayList<String> input = new ArrayList<String>();
        while(scanner.hasNext()){
            input.add(scanner.nextLine());
        }
        scanner.close();
        return input;
    }
    
    public int part1() throws Exception {
        ArrayList<String> input = readInputFile();
        int squareCount = 0;
        for (int i = 0; i < input.size(); i++) {
            for (int j = 0; j < input.get(i).length(); j++) {
                if (input.get(i).charAt(j) == '#') {
                    for (int k = i+1; k < input.size(); k++) {
                        if (input.get(k).charAt(j) == '#') {
                            int sideLength = k - i;
                            if (j + sideLength < input.get(i).length()) {
                                if (input.get(i).charAt(j + sideLength) == '#' && input.get(k).charAt(j + sideLength) == '#') {
                                    squareCount++;
                                }
                            }
                        }
                    }
                }
            }
        }
        System.out.println(squareCount);
        return squareCount;
    }
}