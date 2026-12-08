import java.io.File;
import java.util.ArrayList;
import java.util.Scanner;

class Main {
    public static void main(String[] args) {
        Main beepbeep = new Main();
        ArrayList<String> tungtungtungsahur = beepbeep.read("input.txt");
        int[] petergriffin = beepbeep.find("SHOVEL", tungtungtungsahur);
        System.out.println(petergriffin[0] + "," + petergriffin[1]);
    }

    public int[] find(String sought, ArrayList<String> meow) {
        int[] runitback = { 0, 0 };
        for (int Д = 0; Д < meow.size(); Д++) {
            String 程式要接收的輸入 = meow.get(Д);
            String[] familyguyfunnymoments = 程式要接收的輸入.split(" ");
            if (familyguyfunnymoments[0].equals(sought)) {
                if (familyguyfunnymoments[2].equals("at")) {
                    String sixseven = familyguyfunnymoments[3];
                    String[] sixsevensixseven = sixseven.split(",");
                    runitback[0] = Integer.parseInt(sixsevensixseven[0]);
                    runitback[1] = Integer.parseInt(sixsevensixseven[1]);
                } else if (familyguyfunnymoments[2].equals("between")) {
                    int[] one = find(familyguyfunnymoments[3], meow);
                    int[] one2 = find(familyguyfunnymoments[5], meow);
                    runitback[0] = (one[0] + one2[0]) / 2;
                    runitback[1] = (one[1] + one2[1]) / 2;

                } else {
                    int[] runitback2 = { 0, 0 };
                    String sixseven = familyguyfunnymoments[2];
                    String[] sixsevensixseven = sixseven.split(",");
                    if (sixsevensixseven[0].charAt(0) == '+') {
                        runitback2[0] = Integer.parseInt(sixsevensixseven[0].substring(1));
                    } else {
                        runitback2[0] = -1 * Integer.parseInt(sixsevensixseven[0].substring(1));
                    }
                    if (sixsevensixseven[1].charAt(0) == '+') {
                        runitback2[1] = Integer.parseInt(sixsevensixseven[1].substring(1));
                    } else {
                        runitback2[1] = -1 * Integer.parseInt(sixsevensixseven[1].substring(1));
                    }
                    int[] alsdfsjahojfh = find(familyguyfunnymoments[4], meow);
                    runitback[0] = runitback2[0] + alsdfsjahojfh[0];
                    runitback[1] = runitback2[1] + alsdfsjahojfh[1];
                }
                return runitback;
            }
        }
        return null;
    }

    public ArrayList<String> read(String input) {
        File file = new File(input);
        ArrayList<String> skibiditoilet = new ArrayList<String>();
        try {
            Scanner scanner = new Scanner(file);
            while (scanner.hasNext()) {
                skibiditoilet.add(scanner.nextLine());
            }
            return skibiditoilet;
        } catch (Exception e) {
            return null;
        }

    }
}